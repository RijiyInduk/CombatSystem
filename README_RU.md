# README — Боевая система (PlayerManager)

## Описание

Боевая система реализована в классе `PlayerManager` (Unity, C#). Управляет всеми боевыми взаимодействиями между игроком и врагом: атаками, защитой, статус-эффектами, проверкой смерти и сменой хода. Класс является синглтоном (`PlayerManager.ins`) и сохраняется между сценами через `DontDestroyOnLoad`.

---

## Структура переменных

### `#region PlayerStats` — характеристики игрока

**Финальные значения** (пересчитываются каждые 0.5 сек в `CheckPlayerCharacts()`):

| Переменная | Описание | Ограничение |
|---|---|---|
| `healthMain` / `maxhealthMain` | Текущее и максимальное HP | `health ≤ maxHealth` |
| `attackMain` | Итоговый урон атаки | — |
| `defMain` | Защита в % | 0–50 |
| `critchanceMain` | Шанс критического удара | макс. 50 |
| `stunchanceMain` | Шанс стана | макс. 50 |
| `evasionchanceMain` | Шанс уклонения | макс. 30 (без скилла) |
| `blockchanceMain` | Шанс блока | макс. 30 (без скилла) |
| `bleedchanceMain` / `bleedattackMain` | Шанс и урон кровотечения | chance макс. 50 |
| `poisonchanceMain` / `poisonattackMain` | Шанс и урон яда | — |
| `firechanceMain` / `fireattackMain` | Шанс и урон огня | — |
| `frostchanceMain` / `frostattackMain` | Шанс и урон мороза | — |

**Стартовые значения персонажа** (задаются в Inspector, суммируются с экипировкой):

```
startcharacterHealth        = 1   (по умолчанию)
startcharacterDef           = 1
startcharacterAttack        = 1
startcharacterCritchance    = 0
startcharacterStunchance    = 0
startcharacterEvasionchance = 0
startcharacterBlockchance   = 0
startcharacterBleedchance   = 0
startcharacterBleedAttack   = 1
startcharacterPoisonchance  = 0
startcharacterPoisonAttack  = 0
startcharacterFirechance    = 0
startcharacterFireAttack    = 0
startcharacterFrostchance   = 0
startcharacterFrostAttack   = 0
skillEvasionChance          = 0   (бонус от скиллов)
skillBlockChance            = 0
skillDefence                = 0
startdebuffbleedchance      = 0   (дебафф на шанс кровотечения)
```

**Длительности статус-эффектов** (в ходах):

```
playerPoisonDuration  — яд на игроке
playerBleedDuration   — кровотечение на игроке
playerFireDuration    — огонь на игроке
enemyPoisonDuration   — яд на враге
enemyBleedDuration    — кровотечение на враге
enemyFireDuration     — огонь на враге
```

**Счётчики защиты от повторного наложения статусов:**

```
pPoisonCount   — яд (игрок накладывает на врага)
pBleedCount    — кровотечение
pFireCount     — огонь
pFrozenCount   — мороз
```

---

### `#region ItemsStats` — бонусы от экипировки

> ⚠️ Этот регион **обязателен** для боевой системы. Все переменные суммируются в `CheckPlayerCharacts()` для получения финальных характеристик.

| Слот | Переменные |
|---|---|
| **Оружие** | `weapAttack`, `weapbleedAttack`, `weapbleedchance`, `weapcritchance`, `weapstunchance`, `weapevasionchance`, `weapdefencedebuff` |
| **Щит** | `shieldDef`, `shieldblockchance`, `shieldmaxHealth` |
| **Шлем** | `helmDef`, `helmblockchance`, `helmevasionchance`, `helmmaxHealth` |
| **Броня** | `bodyDef`, `bodyblockchance`, `bodyevasionchance`, `bodymaxHealth` |
| **Сапоги** | `bootsDef`, `bootsblockchance`, `bootsevasionchance`, `bootsmaxHealth` |
| **Кольцо 1** | `ring1Attack`, `ring1bleedAttack`, `ring1bleedchance`, `ring1critchance`, `ring1stunchance`, `ring1evasionchance`, `ring1maxHealth`, `ring1poisonAttack`, `ring1fireAttack`, `ring1frostAttack` |
| **Кольцо 2** | `ring2Attack`, `ring2bleedAttack`, `ring2bleedchance`, `ring2critchance`, `ring2stunchance`, `ring2evasionchance`, `ring2maxHealth`, `ring2poisonAttack`, `ring2fireAttack`, `ring2frostAttack` |
| **Амулет** | `amulAttack`, `amulbleedattack`, `amulbleedchance`, `amulcritchance`, `amulstunchance`, `amulevasionchance`, `amulmaxHealth`, `amulpoisonattack`, `amulfireattack`, `amulfrostattack` |
| **Артефакты 1–3** | `artAttack`, `artDef`, `artBlockChance`, `artbleedattack`, `artbleedchance`, `artcritchance`, `artstunchance`, `artevasionchance`, `artmaxHealth`, `artpoisonattack`, `artfireattack`, `artfrostattack` (по 3 индекса: `1`, `2`, `3`) |

**Не используются в боевой логике:**
- `startcharacterBonusExp` — только в методе `ExpInfo()`
- `startcharacterBonusGold` — не задействован в бою

---

### Вспомогательные боевые переменные

```csharp
// Параметры броска (генерируются в CheckParameters(), диапазон 1–100)
int critparam, stunparam, evasionparam, blockparam;
int poisonparam, bloodparam, fireparam, frozenparam;

// Текущий урон после применения защиты
int currentAttack;

// Таймер цепочки Invoke (накапливается для очерёдности вызовов)
float apC;
```

**Флаги:**

```csharp
bool hodPlayer        — сейчас ход игрока
bool hodEnemy         — сейчас ход врага
bool playerDead       — игрок мёртв (защита от двойного вызова смерти)
bool evasionSkill100  — скилл снимает ограничение уклонения в 30%
bool blockSkill100    — скилл снимает ограничение блока в 30%
bool defenceSkill30 / defenceSkill40 / defenceSkill50 — уровни скилла защиты
```

---

## Методы боевой системы

### Инициализация и пересчёт

```
CheckPlayerCharacts()   — суммирует startcharacter* + ItemsStats → финальные *Main значения
CheckParameters()       — бросок рандома 1–100 для всех параметров (крит, стан, уклон, блок, яд, кровь, огонь, мороз)
```

### Ход игрока → атака врага

```
NewAttackBut()               — точка входа (кнопка атаки в UI)
CheckEnemyEvasionandBlock()  — проверка: враг уклонился / заблокировал / получил удар
AttackPlayerToEnemy()        — диспетчер: выбирает тип атаки по stunparam и critparam
PlayerProstayaAttack()       — обычный удар
PlayerCritAttack()           — критический удар (урон × 3)
PlayerStunAttack()           — атака + стан врага (ход снова у врага)
PlayerStunandCritAttack()    — критический удар + стан врага
PlayerPoisonAttack()         — наложение яда на врага (duration = 2)
PlayerBleedAttack()          — наложение кровотечения на врага (duration = 2)
PlayerFireBombAttack()       — наложение огня на врага (duration = 2)
PlayerFrostBombAttack()      — наложение мороза + мгновенный урон frostattackMain
```

### Ход врага → атака игрока

```
AttackEnemyToPlayer()        — диспетчер для рангов Casual / Elite / Boss
EnemyProstayaAttack()        — обычный удар врага
EnemyCritAttack()            — крит врага (урон × 3)
EnemyStunAttack()            — удар + стан игрока (hodEnemy = true)
EnemyStunandCritAttack()     — крит + стан игрока
EnemyFrozenAttack()          — заморозка игрока (hodEnemy = true, ход пропускается)
EnemyPoisonAttack()          — яд на игрока (playerPoisonDuration = 2)
EnemyBleedAttack()           — кровотечение на игрока (playerBleedDuration = 2)
EnemyFireAttack()            — огонь на игрока (playerFireDuration = 2)
EnemyUron20()                — скилл: урон = 25% от maxhealthMain
EnemyStunSkillAttack()       — скилл: обычный урон + стан игрока
```

### Защита

```
PlayerEvasion()   — игрок уклонился: сброс hodEnemy→false, hodPlayer→true, ход к врагу (PostUron)
PlayerBlock()     — игрок заблокировал: то же самое
EnemyEvasion()    — враг уклонился: сброс pPoisonCount/pBleedCount/pFireCount, ход к врагу
EnemyBlock()      — враг заблокировал: то же самое
```

### Post-урон (тик статусов + проверка смерти)

Вызываются **перед сменой хода** — сначала тикают активные статусы, затем проверяется смерть.

```
ProverkaPostUronaPlayer()          — тик яд/кровь/огонь на игроке → проверка смерти → атака врага (если жив)
ProverkaPostUronaEnemy()           — тик яд/кровь/огонь на враге → проверка смерти → ход врага (если жив)
ProverkaPostUronaStunPlayer()      — то же, но после стана игрока (ход остаётся у врага)
ProverkaPostUronaStunEnemy()       — то же, но после стана врага (показывает панель атаки)
ProverkaPosturonaFrozenPlayer()    — то же, но после заморозки (враг бьёт ещё раз)
```

### Тик статус-эффектов

```
CheckPlayerPoisonStatus()   — duration−1, урон = EnemyManager.poisonAttack → healthMain
CheckPlayerBleedStatus()    — duration−1, урон = EnemyManager.bleedAttack  → healthMain
CheckPlayerFireStatus()     — duration−1, урон = EnemyManager.fireAttack   → healthMain
CheckEnemyPoisonStatus()    — duration−1, урон = poisonattackMain → EnemyManager.health
CheckEnemyBleedStatus()     — duration−1, урон = bleedattackMain  → EnemyManager.health
CheckEnemyFireStatus()      — duration−1, урон = fireattackMain   → EnemyManager.health
```

### Смерть и окончание боя

```
EnemyDead()                    — враг умер: начисление опыта, сброс статусов, показ кнопки возврата
EnemyDeadForPostUron()         — смерть врага после тика статусов (переход хода к врагу если жив)
EnemyDeadForPostUronAndStun()  — смерть врага после стана (показ панели атаки если жив)
PlayerDead()                   — игрок умер: остановка боя, анимация смерти, открытие окна GameOver
ActiveDeadWindow()             — окно GameOver: сброс прогресса, уничтожение врагов
ActiveDeadWindowCellar()       — окно GameOver для данжа: сохраняет текущий этаж
```

### Вспомогательные

```
AddAttackAndSkillsToElite()    — обновляет пул атак Elite/Boss и выбирает следующий тип удара
ShowAttackPanel()              — показывает панель атаки игрока
HideAttackPanel()              — скрывает панель атаки
ExpInfo()                      — выводит строку с полученным опытом в UI
ObnulPlayerCharac()            — сброс всех startcharacter* до дефолтных значений (вызывается при смерти)
```

---

## Формулы урона

**Обычный урон:**
```
currentAttack = attack - (attack × defence / 100)
```

**Критический урон (×3):**
```
currentAttack = 3 × (attack - (attack × defence / 100))
```

**Скилл EnemyUron20 (25% от макс. HP):**
```
currentAttack = Round(maxhealthMain × 0.25)
```

---

## Порядок боевого хода (схема)

```
[Кнопка атаки] NewAttackBut()
    └─► ProverkaPostUronaPlayer()      ← тик статусов игрока
            └─► ProverkaDeathPlayer()  ← проверка смерти игрока
                    └─► CheckEnemyEvasionandBlock()
                            ├─ EnemyEvasion() / EnemyBlock()
                            │       └─► ProverkaPostUronaEnemy()
                            └─ AttackPlayerToEnemy()
                                    ├─ PlayerProstayaAttack()
                                    ├─ PlayerCritAttack()
                                    ├─ PlayerStunAttack()
                                    └─ ...
                                            └─► ProverkaPostUronaEnemy()
                                                    └─► EnemyDeadForPostUron()
                                                            ├─ EnemyDead()
                                                            └─► AttackEnemyToPlayer()
```

---

## Зависимости (внешние менеджеры)

| Менеджер | Используется для |
|---|---|
| `EnemyManager.ins` | Характеристики врага: `health`, `attack`, `defence`, `critchance`, `stunchance`, `bleedChance`, `poisonChance`, `fireChance`, `frozenChance`, `rankEnemy`, `nameCreep` |
| `UIManager.ins` | Отображение HP, статусов, строк урона |
| `SkillsManager.ins` | VFX-эффекты, CD скиллов, уровень |
| `SpawnFightRoom.ins` | Анимации игрока, тип оружия (`curWeap`) |
| `SoundsManager.ins` | Звуки ударов, статусов, смерти |
| `GumeManager.ins` | Флаги состояния игры (`fightOn`, `hitOn`, `raidOn`) |
| `LocalizationManager.ins` | Локализованные строки статусов в UI |
