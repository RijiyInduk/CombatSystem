using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static System.Net.Mime.MediaTypeNames;


public class PlayerManager : MonoBehaviour
{
    public static PlayerManager ins;
    public string language;
    [Space]
    #region PlayerStats
    //Player
    public int healthMain;
    public int maxhealthMain;
    public int attackMain;
    public int defMain;
    public int poisonattackMain;
    public int bleedattackMain;
    public int fireattackMain;
    public int frostattackMain;
    public int critchanceMain;
    public int stunchanceMain;
    public int evasionchanceMain;
    public int blockchanceMain;
    public int bleedchanceMain;
    public int poisonchanceMain;
    public int firechanceMain;
    public int frostchanceMain;
    [Space]
    public int startcharacterHealth = 1;
    public int startcharacterDef = 1;
    public int startcharacterAttack = 1;
    public int startcharacterEvasionchance = 0;
    public int startcharacterCritchance = 0;
    public int startcharacterStunchance = 0;
    public int startcharacterBlockchance = 0;
    public int startcharacterBleedchance = 0;
    public int startcharacterBleedAttack = 1;
    public int startcharacterFirechance = 0;
    public int startcharacterFireAttack = 0;
    public int startcharacterPoisonchance = 0;
    public int startcharacterPoisonAttack = 0;
    public int startcharacterFrostchance = 0;
    public int startcharacterFrostAttack = 0;
    public int startcharacterBonusExp = 0;
    public int startcharacterBonusGold = 0;
    public int skillEvasionChance = 0;
    public int skillBlockChance = 0;
    public int skillDefence = 0;
    public int startdebuffbleedchance = 0;
    [Space]
    //statuses
    public int playerPoisonDuration;
    public int playerBleedDuration;
    public int playerFireDuration;
    public int enemyPoisonDuration;
    public int enemyBleedDuration;
    public int enemyFireDuration;
    [Space]
    // chtobi chasto ne nakladivat skill
    public int pPoisonCount;
    public int pBleedCount;
    public int pFireCount;
    public int pFrozenCount;
    #endregion
    #region ItemsStats
    [Space]
    //Weap
    public int weapAttack;
    public int weapbleedAttack;
    public int weapbleedchance;
    public int weapcritchance;
    public int weapstunchance;
    public int weapevasionchance;
    public int weapdefencedebuff;
    [Space]
    //Shield
    public int shieldDef;
    public int shieldblockchance;
    public int shieldmaxHealth;
    [Space]
    //Helmet
    public int helmDef;
    public int helmblockchance;
    public int helmevasionchance;
    public int helmmaxHealth;
    [Space]
    //Body
    public int bodyDef;
    public int bodyblockchance;
    public int bodyevasionchance;
    public int bodymaxHealth;
    [Space]
    //Boots
    public int bootsDef;
    public int bootsblockchance;
    public int bootsevasionchance;
    public int bootsmaxHealth;
    [Space]
    //Ring
    public int ring1Attack;
    public int ring1bleedAttack;
    public int ring1bleedchance;
    public int ring1critchance;
    public int ring1stunchance;
    public int ring1evasionchance;
    public int ring1maxHealth;
    public int ring2Attack;
    public int ring2bleedAttack;
    public int ring2bleedchance;
    public int ring2critchance;
    public int ring2stunchance;
    public int ring2evasionchance;
    public int ring2maxHealth;
    public int ring1poisonAttack, ring2poisonAttack;
    public int ring1fireAttack, ring2fireAttack;
    public int ring1frostAttack, ring2frostAttack;
    [Space]
    //Amulet
    public int amulAttack;
    public int amulbleedattack;
    public int amulbleedchance;
    public int amulcritchance;
    public int amulstunchance;
    public int amulevasionchance;
    public int amulmaxHealth;
    public int amulpoisonattack;
    public int amulfireattack;
    public int amulfrostattack;
    [Space]
    //Artefact
    public int artAttack1; public int artAttack2; public int artAttack3;
    public int artDef1; public int artDef2; public int artDef3;
    public int artBlockChance1; public int artBlockChance2; public int artBlockChance3;
    public int artbleedattack1; public int artbleedattack2; public int artbleedattack3;
    public int artbleedchance1; public int artbleedchance2; public int artbleedchance3;
    public int artcritchance1; public int artcritchance2; public int artcritchance3;
    public int artstunchance1; public int artstunchance2; public int artstunchance3;
    public int artevasionchance1; public int artevasionchance2; public int artevasionchance3;
    public int artmaxHealth1; public int artmaxHealth2; public int artmaxHealth3;
    public int artpoisonattack1; public int artpoisonattack2; public int artpoisonattack3;
    public int artfireattack1; public int artfireattack2; public int artfireattack3;
    public int artfrostattack1; public int artfrostattack2; public int artfrostattack3;
    #endregion
    [Space]
    //check parametres
    public int currentAttack;
    public int critparam;
    public int stunparam;
    public int evasionparam;
    public int blockparam;
    public int poisonparam;
    public int bloodparam;
    public int fireparam;
    public int frozenparam;
    [Space]
    //qaunts
    public float apC;  
    [Space]
    public bool hodEnemy = false;
    public bool hodPlayer = false;
    public bool playerDead = false;
    [Space]//for skills
    public bool evasionSkill100 = false;
    public bool blockSkill100 = false;

    private Coroutine prdCoroutine;


    private void Awake()
    {
        if (ins == null)
        {
            ins = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (ins != this)
        {
            Destroy(ins.gameObject);
            ins = this;
        }
    }

    private void Start()
    {
        language = PlayerPrefs.GetString("Language");
        prdCoroutine = StartCoroutine(CheckPlayerStats());
    }


    IEnumerator CheckPlayerStats()
    {
        // Infinite loop: runs as long as the object is active
        while (true)
        {
            CheckPlayerCharacts();
            CheckPlayerStatuses();


            if (GumeManager.ins.fightOn || GumeManager.ins.raidOn)
            {
                UIManager.ins.healthPlayerBar.text = $"{healthMain}/{maxhealthMain}";
            }

            // Wait 0.5 seconds (twice per second)
            yield return new WaitForSeconds(0.5f);
        }
    }

    public void CheckPlayerCharacts()
    {
        maxhealthMain = startcharacterHealth + shieldmaxHealth + helmmaxHealth + bodymaxHealth + bootsmaxHealth + ring1maxHealth + ring2maxHealth + amulmaxHealth + artmaxHealth1 + artmaxHealth2 + artmaxHealth3;
        defMain = startcharacterDef + shieldDef + helmDef + bodyDef + bootsDef + artDef1 + artDef2 + artDef3 + skillDefence - weapdefencedebuff;
        blockchanceMain = startcharacterBlockchance + helmblockchance + bodyblockchance + bootsblockchance + shieldblockchance + artBlockChance1 + artBlockChance2 + artBlockChance3 + skillBlockChance;
        evasionchanceMain = startcharacterEvasionchance + helmevasionchance + bodyevasionchance + bootsevasionchance + ring1evasionchance + ring2evasionchance + amulevasionchance + artevasionchance1 + artevasionchance2 + artevasionchance3 + skillEvasionChance + weapevasionchance;

        attackMain = startcharacterAttack + weapAttack + ring1Attack + ring2Attack + amulAttack + artAttack1 + artAttack2 + artAttack3;

        bleedchanceMain = startcharacterBleedchance + startdebuffbleedchance + weapbleedchance + ring1bleedchance + ring2bleedchance + amulbleedchance + artbleedchance1 + artbleedchance2 + artbleedchance3;
        bleedattackMain = startcharacterBleedAttack + weapbleedAttack + ring1bleedAttack + ring2bleedAttack + amulbleedattack + artbleedattack1 + artbleedattack2 + artbleedattack3;

        poisonchanceMain = startcharacterPoisonchance;
        poisonattackMain = startcharacterPoisonAttack + ring1poisonAttack + ring2poisonAttack + amulpoisonattack + artpoisonattack1 + artpoisonattack2 + artpoisonattack3;

        firechanceMain = startcharacterFirechance;
        fireattackMain = startcharacterFireAttack + ring1fireAttack + ring2fireAttack + amulfireattack + artfireattack1 + artfireattack2 + artfireattack3;

        frostchanceMain = startcharacterFrostchance;
        frostattackMain = startcharacterFrostAttack + ring1frostAttack + ring2frostAttack + amulfrostattack + artfrostattack1 + artfrostattack2 + artfrostattack3;

        critchanceMain = startcharacterCritchance + weapcritchance + ring1critchance + ring2critchance + amulcritchance + artcritchance1 + artcritchance2 + artcritchance3;
        stunchanceMain = startcharacterStunchance + weapstunchance + ring1stunchance + ring2stunchance + amulstunchance + artstunchance1 + artstunchance2 + artstunchance3;

        if (healthMain > maxhealthMain)
        {
            healthMain = maxhealthMain;
        }

        if (defMain > 50)
        {
            defMain = 50;
        }

        if (defMain < 0)
        {
            defMain = 0;
        }

        if (blockchanceMain > 30 && !blockSkill100)
        {
            blockchanceMain = 30;
        }

        if (evasionchanceMain > 30 && !evasionSkill100)
        {
            evasionchanceMain = 30;
        }

        if (critchanceMain > 50)
        {
            critchanceMain = 50;
        }

        if (stunchanceMain > 50)
        {
            stunchanceMain = 50;
        }

        if (bleedchanceMain > 50)
        {
            bleedchanceMain = 50;
        }

        if (bleedchanceMain > 50)
        {
            bleedchanceMain = 50;
        }
    }

    public void CheckPlayerStatuses()//0-bleed, 1-poison, 2-fire
    {
        if (playerBleedDuration > 0)
        {
            UIManager.ins.statusPanel.SetActive(true);
            UIManager.ins.playerStatusesPic[0].SetActive(true);
            UIManager.ins.pTXTStatuses[0].text = $"{playerBleedDuration}";
        }
        else
        {
            UIManager.ins.statusPanel.SetActive(true);
            UIManager.ins.pTXTStatuses[0].text = $"";
            UIManager.ins.playerStatusesPic[0].SetActive(false);
        }

        if (playerPoisonDuration > 0)
        {
            UIManager.ins.statusPanel.SetActive(true);
            UIManager.ins.playerStatusesPic[1].SetActive(true);
            UIManager.ins.pTXTStatuses[1].text = $"{playerPoisonDuration}";
        }
        else
        {
            UIManager.ins.statusPanel.SetActive(true);
            UIManager.ins.pTXTStatuses[1].text = $"";
            UIManager.ins.playerStatusesPic[1].SetActive(false);
        }

        if (playerFireDuration > 0)
        {
            UIManager.ins.statusPanel.SetActive(true);
            UIManager.ins.playerStatusesPic[2].SetActive(true);
            UIManager.ins.pTXTStatuses[2].text = $"{playerFireDuration}";
        }
        else
        {
            UIManager.ins.statusPanel.SetActive(true);
            UIManager.ins.pTXTStatuses[2].text = $"";
            UIManager.ins.playerStatusesPic[2].SetActive(false);
        }

        if (playerBleedDuration <= 0 && playerPoisonDuration <= 0 && playerFireDuration <= 0)
        {
            UIManager.ins.statusPanel.SetActive(false);
        }
    }



    //ATTACK BUTTON
    #region Attack 
    public void NewAttackBut()
    {
        if (GumeManager.ins.fightOn && !GumeManager.ins.hitOn && hodPlayer && !hodEnemy)
        {
            GumeManager.ins.hitOn = true;
            HideAttackPanel();

            //For Arrow
            if (SpawnFightRoom.ins.curWeap == "Bow")
            {
                SpawnFightRoom.ins.ShootArrow();
            }

            SkillsManager.ins.MinusSecCD();//For Skills

            if (EnemyManager.ins.rankEnemy != "Casual")
            {
                var objs = GameObject.FindGameObjectsWithTag("StatusPic");
                if (objs != null)
                {
                    for (int i = 0; i < objs.Length; i++)
                    {
                        Destroy(objs[i]);
                    }
                }
            }

            if (hodPlayer && !hodEnemy)
            {
                CheckPostUronaPlayer();
            }

            //PlayerAnimation
            SpawnFightRoom.ins.OnPMAttackAnimation();
        }
    }

    #region POST URON

    //Post Uron
    public void CheckPostUronaPlayer() //0-Heal,1-Stun, 2-FinalHit, 3-React, 4-BloodCst, 5-PoisonCst, 6-FireCst, 7-FrozenCst PlayVFX
    //0-Blood, 1-Poison, 2-Fire, 3-Frost, 4-Block, 5-Evasion PlayStatusVFX
    {
        apC = 0.5f;
        float abc = 0.25f;

        if (playerPoisonDuration > 0)
        {
            Invoke("CheckPlayerPoisonStatus", apC);
            apC += abc;
        }
        else
        {
            SkillsManager.ins.StopVFXStatus(1);
        }

        if (playerBleedDuration > 0)
        {
            Invoke("CheckPlayerBleedStatus", apC);
            apC += abc;
        }
        else
        {
            SkillsManager.ins.StopVFXStatus(0);
        }

        if (playerFireDuration > 0)
        {
            Invoke("CheckPlayerFireStatus", apC);
            apC += abc;
        }
        else
        {
            SkillsManager.ins.StopVFXStatus(2);
        }

        Invoke(nameof(CheckDeathPlayer), apC);
    }

    public void CheckDeathPlayer()
    {
        if (healthMain <= 0 && !playerDead)
        {
            playerDead = true;
            PlayerDead();
        }
        else
        {
            if (hodPlayer && !hodEnemy)
            {
                CheckEnemyEvasionandBlock();
            }
        }
    }

    public void CheckPostUronaStunPlayer()
    {
        apC = 0.5f;
        float abc = 0.25f;

        if (playerPoisonDuration > 0)
        {
            Invoke("CheckPlayerPoisonStatus", apC);
            apC += abc;
        }
        else
        {
            SkillsManager.ins.StopVFXStatus(1);
        }

        if (playerBleedDuration > 0)
        {
            Invoke("CheckPlayerBleedStatus", apC);
            apC += abc;
        }
        else
        {
            SkillsManager.ins.StopVFXStatus(0);
        }

        if (playerFireDuration > 0)
        {
            Invoke("CheckPlayerFireStatus", apC);
            apC += abc;
        }
        else
        {
            SkillsManager.ins.StopVFXStatus(2);
        }

        if (healthMain <= 0 && !playerDead)
        {
            playerDead = true;
            Invoke("PlayerDead", apC);
        }
        else
        {
            if (hodEnemy && !hodPlayer)
            {
                Invoke("CheckPostUronaEnemy", apC);
            }
        }
    }

    public void CheckPosturonaFrozenPlayer()
    {
        apC = 0.5f;
        float abc = 0.25f;

        if (playerPoisonDuration > 0)
        {
            Invoke("CheckPlayerPoisonStatus", apC);
            apC += abc;
        }
        else
        {
            SkillsManager.ins.StopVFXStatus(1);
        }

        if (playerBleedDuration > 0)
        {
            Invoke("CheckPlayerBleedStatus", apC);
            apC += abc;
        }
        else
        {
            SkillsManager.ins.StopVFXStatus(0);
        }

        if (playerFireDuration > 0)
        {
            Invoke("CheckPlayerFireStatus", apC);
            apC += abc;
        }
        else
        {
            SkillsManager.ins.StopVFXStatus(2);
        }

        if (hodEnemy)
        {
            Invoke("EnemySimpleAttack", apC);
            apC += abc;
        }

        if (healthMain <= 0 && !playerDead)
        {
            playerDead = true;
            Invoke("PlayerDead", apC);
        }
        else
        {
            if (hodEnemy && !hodPlayer)
            {
                Invoke(nameof(ShowAttackPanel), apC);
                Invoke($"SkillsManager.ins.StopVFXStatus({3})", 1);
                //SkillsManager.ins.StopVFXStatus(3);
                SkillsManager.ins.StopVFXStatus(4);
                SkillsManager.ins.StopVFXStatus(5);
            }
        }
    }

    public void CheckPostUronaEnemy()
    {
        apC = 0.5f;
        float abc = 0.25f;

        if (enemyPoisonDuration > 0)
        {
            Invoke(nameof(CheckEnemyPoisonStatus), apC);
            apC += abc;
        }

        if (enemyBleedDuration > 0)
        {
            Invoke(nameof(CheckEnemyBleedStatus), apC);
            apC += abc;
        }

        if (enemyFireDuration > 0)
        {
            Invoke(nameof(CheckEnemyFireStatus), apC);
            apC += abc;
        }

        Invoke(nameof(EnemyDeadForPostUron), apC);
    }

    public void CheckPostUronaStunEnemy()
    {
        apC = 0.5f;
        float abc = 0.25f;

        if (enemyPoisonDuration > 0)
        {
            Invoke("CheckEnemyPoisonStatus", apC);
            apC += abc;
        }

        if (enemyBleedDuration > 0)
        {
            Invoke("CheckEnemyBleedStatus", apC);
            apC += abc;
        }

        if (enemyFireDuration > 0)
        {
            Invoke("CheckEnemyFireStatus", apC);
            apC += abc;
        }

        Invoke(nameof(EnemyDeadForPostUronAndStun), apC);
    }


    #endregion

    #region STATUSES
    //PLAYER
    public void CheckPlayerPoisonStatus()//check info about poisen
    {
        playerPoisonDuration -= 1;

        UIManager.ins.StatusPlayer($"{EnemyManager.ins.poisonAttack}", "Green");

        healthMain -= EnemyManager.ins.poisonAttack;
        //Sound 0-HitFlesh, 1-HitArmor, 2-Stun, 3-Block, 4-Crit, 5-Dodge, 6-Blood/Poison, 7-Fire, 8-Frozen        
        SoundsManager.ins.PlaySkillSound(SkillSound.BloodPoison);
    }

    public void CheckPlayerBleedStatus()//check info about bleed
    {
        playerBleedDuration -= 1;

        UIManager.ins.StatusPlayer($"{EnemyManager.ins.bleedAttack}", "Red");

        healthMain -= EnemyManager.ins.bleedAttack;
        //Sound 0-HitFlesh, 1-HitArmor, 2-Stun, 3-Block, 4-Crit, 5-Dodge, 6-Blood/Poison, 7-Fire, 8-Frozen
        SoundsManager.ins.PlaySkillSound(SkillSound.BloodPoison);
    }

    public void CheckPlayerFireStatus()
    {
        playerFireDuration -= 1;

        UIManager.ins.StatusPlayer($"{EnemyManager.ins.fireAttack}", "Yellow");

        healthMain -= EnemyManager.ins.fireAttack;
        //Sound 0-HitFlesh, 1-HitArmor, 2-Stun, 3-Block, 4-Crit, 5-Dodge, 6-Blood/Poison, 7-Fire, 8-Frozen        
        SoundsManager.ins.PlaySkillSound(SkillSound.Fire);
    }

    //ENEMY
    public void CheckEnemyPoisonStatus()//check info about poisen
    {
        enemyPoisonDuration -= 1;

        UIManager.ins.StatusEnemy($"{poisonattackMain}", "Green");

        EnemyManager.ins.health -= poisonattackMain;
        //Sound 0-HitFlesh, 1-HitArmor, 2-Stun, 3-Block, 4-Crit, 5-Dodge, 6-Blood/Poison, 7-Fire, 8-Frozen
        SoundsManager.ins.PlaySkillSound(SkillSound.BloodPoison);
    }

    public void CheckEnemyBleedStatus()//check info about bleed
    {
        enemyBleedDuration -= 1;

        UIManager.ins.StatusEnemy($"{bleedattackMain}", "Red");

        EnemyManager.ins.health -= bleedattackMain;
        //Sound 0-HitFlesh, 1-HitArmor, 2-Stun, 3-Block, 4-Crit, 5-Dodge, 6-Blood/Poison, 7-Fire, 8-Frozen
        SoundsManager.ins.PlaySkillSound(SkillSound.BloodPoison);
    }

    public void CheckEnemyFireStatus()//check info about bleed
    {
        enemyFireDuration -= 1;

        UIManager.ins.StatusEnemy($"{fireattackMain}", "Yellow");

        EnemyManager.ins.health -= fireattackMain;
        //Sound 0-HitFlesh, 1-HitArmor, 2-Stun, 3-Block, 4-Crit, 5-Dodge, 6-Blood/Poison, 7-Fire, 8-Frozen
        SoundsManager.ins.PlaySkillSound(SkillSound.Fire);
    }
    #endregion

    #region ENEMY ATTACK
    //Enemy Attack  
    public void AttackEnemyToPlayer()//**********
    {
        hodPlayer = false;
        if (EnemyManager.ins.rankEnemy == "Casual")
        {
            if (EnemyManager.ins.health > 0 && hodEnemy)
            {
                //Check player evasion
                CheckParameters();

                if (evasionparam <= evasionchanceMain)//Player evade
                {
                    PlayerEvasion();
                }//Check player  block
                else if (blockparam <= blockchanceMain)//player blocked
                {
                    PlayerBlock();
                }
                else//Enemy Attack
                {
                    EnemyManager.ins.enemyAttackTrue = true;//For animations

                    if (frozenparam <= EnemyManager.ins.frozenChance)//Check frost
                    {
                        EnemyFrozenAttack();
                    }
                    else if (stunparam <= EnemyManager.ins.stunchance)//Check stun
                    {
                        if (critparam <= EnemyManager.ins.critchance)//Stun and Crit
                        {
                            EnemyStunandCritAttack();
                        }
                        else//only Stun
                        {
                            EnemyStunAttack();
                        }
                    }
                    else//check na crit
                    {
                        if (critparam <= EnemyManager.ins.critchance)//check na crit
                        {
                            EnemyCritAttack();
                        }
                        else//simple attack
                        {
                            EnemySimpleAttack();
                        }
                    }
                }
            }
        }
        else if (EnemyManager.ins.rankEnemy == "Elite")
        {
            if (EnemyManager.ins.evasionChance >= 50)
            {
                EnemyManager.ins.evasionChance -= 50;
            }

            if (EnemyManager.ins.blockchance >= 50)
            {
                EnemyManager.ins.blockchance -= 50;
            }

            if (EnemyManager.ins.nameEnemyAttack == "SimpleAttack")
            {
                EnemyManager.ins.pullEnemyAttacks.Remove(EnemyManager.ins.pullEnemyAttacks[EnemyManager.ins.skillIndex]);
                if (EnemyManager.ins.health > 0 && hodEnemy)
                {
                    //check player na uklonenie
                    CheckParameters();
                    if (evasionparam <= evasionchanceMain)//Player evaded
                    {
                        PlayerEvasion();
                    }//check player na block
                    else if (blockparam <= blockchanceMain)//player block
                    {
                        PlayerBlock();
                    }
                    else//Enemy Attack
                    {
                        EnemyManager.ins.enemyAttackTrue = true;//Dlya animations

                        if (frozenparam <= EnemyManager.ins.frozenChance)//check frost
                        {
                            EnemyFrozenAttack();
                        }
                        else if (stunparam <= EnemyManager.ins.stunchance)//checkstun
                        {
                            if (critparam <= EnemyManager.ins.critchance)//Stun and Crit
                            {
                                EnemyStunandCritAttack();
                            }
                            else//only Stun
                            {
                                EnemyStunAttack();
                            }
                        }
                        else//check crit
                        {
                            if (critparam <= EnemyManager.ins.critchance)//check crit
                            {
                                EnemyCritAttack();
                            }
                            else//simple attack
                            {
                                EnemySimpleAttack();
                            }
                        }
                    }
                }
            }
            else if (EnemyManager.ins.nameEnemyAttack == "Skill")//*******
            {
                EnemyManager.ins.pullEnemyAttacks.Remove(EnemyManager.ins.pullEnemyAttacks[EnemyManager.ins.skillIndex]);
                EnemyManager.ins.pullEnemyAttacks.Add("SimpleAttack");
                if (EnemyManager.ins.health > 0 && hodEnemy)
                {
                    //check player evasion
                    CheckParameters();
                    if (evasionparam <= evasionchanceMain)//Player evaded
                    {
                        PlayerEvasion();
                    }//check player block
                    else if (blockparam <= blockchanceMain)//player blocked
                    {
                        PlayerBlock();
                    }
                    else//Enemy Skill Attack
                    {
                        EnemyManager.ins.enemyAttackTrue = true;//for animations

                        if (EnemyManager.ins.nameCreep == "EliteRat")
                        {
                            EnemyManager.ins.PoisonAndBleedSkillEnemy();
                        }
                        else if (EnemyManager.ins.nameCreep == "EliteDog")
                        {
                            EnemyManager.ins.BleedSkillEnemy();
                        }
                        else if (EnemyManager.ins.nameCreep == "EliteWolf")
                        {
                            EnemyManager.ins.BleedSkillEnemy();
                        }
                        else if (EnemyManager.ins.nameCreep == "EliteBoar")
                        {
                            EnemyManager.ins.StunAndHitSkillEnemy();
                        }
                        else if (EnemyManager.ins.nameCreep == "EliteGoblinDagger")
                        {
                            EnemyManager.ins.DeathHitSkillEnemy();
                        }
                        else if (EnemyManager.ins.nameCreep == "EliteGoblinAxe")
                        {
                            EnemyManager.ins.StunAndHitSkillEnemy();
                        }
                        else if (EnemyManager.ins.nameCreep == "EliteRobberDagger")
                        {
                            EnemyManager.ins.DeathHitSkillEnemy();
                        }
                        else if (EnemyManager.ins.nameCreep == "EliteRobberMace")
                        {
                            EnemyManager.ins.StunAndHitSkillEnemy();
                        }
                        else if (EnemyManager.ins.nameCreep == "EliteCultist")
                        {
                            EnemyManager.ins.PoisonSkillEnemy();
                        }
                        else if (EnemyManager.ins.nameCreep == "EliteSkelet")
                        {
                            EnemyManager.ins.BleedSkillEnemy();
                        }
                        else if (EnemyManager.ins.nameCreep == "EliteZombie")
                        {
                            EnemyManager.ins.PoisonSkillEnemy();
                        }
                        else if (EnemyManager.ins.nameCreep == "EliteDemon")
                        {
                            EnemyManager.ins.FireSkillEnemy();
                        }
                        else if (EnemyManager.ins.nameCreep == "EliteWaterElem")
                        {
                            EnemyManager.ins.StunAndHitSkillEnemy();
                        }
                        else if (EnemyManager.ins.nameCreep == "EliteFireElem")
                        {
                            EnemyManager.ins.FireSkillEnemy();
                        }
                    }
                }
            }

            AddAttackAndSkillsToElite();
        }
        else if (EnemyManager.ins.rankEnemy == "Boss")//********
        {
            if (EnemyManager.ins.evasionChance >= 50)
            {
                EnemyManager.ins.evasionChance -= 50;
            }

            if (EnemyManager.ins.blockchance >= 50)
            {
                EnemyManager.ins.blockchance -= 50;
            }

            if (EnemyManager.ins.nameEnemyAttack == "SimpleAttack")
            {
                EnemyManager.ins.pullEnemyAttacks.Remove(EnemyManager.ins.pullEnemyAttacks[EnemyManager.ins.skillIndex]);
                if (EnemyManager.ins.health > 0 && hodEnemy)
                {
                    //check player evasion
                    CheckParameters();
                    if (evasionparam <= evasionchanceMain)//Player uvernulsya
                    {
                        PlayerEvasion();
                    }//cehck player block
                    else if (blockparam <= blockchanceMain)//player zablochil
                    {
                        PlayerBlock();
                    }
                    else//Enemy Attack
                    {
                        EnemyManager.ins.enemyAttackTrue = true;//Dlya animations

                        if (frozenparam <= EnemyManager.ins.frozenChance)//check frost
                        {
                            EnemyFrozenAttack();
                        }
                        else if (stunparam <= EnemyManager.ins.stunchance)//check Stun
                        {
                            if (critparam <= EnemyManager.ins.critchance)//Stun and Crit
                            {
                                EnemyStunandCritAttack();
                            }
                            else//only Stun
                            {
                                EnemyStunAttack();
                            }
                        }
                        else//check crit
                        {
                            if (critparam <= EnemyManager.ins.critchance)//check crit
                            {
                                EnemyCritAttack();
                            }
                            else//simple attack
                            {
                                EnemySimpleAttack();
                            }
                        }
                    }
                }
            }
            else if (EnemyManager.ins.nameEnemyAttack == "Skill")
            {
                EnemyManager.ins.pullEnemyAttacks.Remove(EnemyManager.ins.pullEnemyAttacks[EnemyManager.ins.skillIndex]);
                EnemyManager.ins.pullEnemyAttacks.Add("SimpleAttack");
                if (EnemyManager.ins.health > 0 && hodEnemy)
                {
                    //checkplayer evasion
                    CheckParameters();
                    if (evasionparam <= evasionchanceMain)//Player evaded
                    {
                        PlayerEvasion();
                    }//check player block
                    else if (blockparam <= blockchanceMain)//player blocked
                    {
                        PlayerBlock();
                    }
                    else//Enemy Skill Attack
                    {
                        EnemyManager.ins.enemyAttackTrue = true;//for animations

                        if (EnemyManager.ins.nameCreep == "BossForest")
                        {
                            int magic = Random.Range(0, 2);

                            if (magic == 0)
                            {
                                EnemyManager.ins.DeathHitSkillEnemy();
                            }
                            else if (magic == 1)
                            {
                                EnemyManager.ins.StunAndHitSkillEnemy();
                            }
                        }
                        else if (EnemyManager.ins.nameCreep == "BossCave")
                        {
                            int magic = Random.Range(0, 2);

                            if (magic == 0)
                            {
                                EnemyManager.ins.DeathHitSkillEnemy();
                            }
                            else if (magic == 1)
                            {
                                EnemyManager.ins.StunAndHitSkillEnemy();
                            }
                        }
                        else if (EnemyManager.ins.nameCreep == "BossTown")
                        {
                            int magic = Random.Range(0, 2);

                            if (magic == 0)
                            {
                                EnemyManager.ins.DeathHitSkillEnemy();
                            }
                            else if (magic == 1)
                            {
                                EnemyManager.ins.StunAndHitSkillEnemy();
                            }
                        }
                        else if (EnemyManager.ins.nameCreep == "Lich1Floor")
                        {
                            int magic = Random.Range(0, 2);

                            if (magic == 0)
                            {
                                EnemyManager.ins.BleedSkillEnemy();
                            }
                            else if (magic == 1)
                            {
                                EnemyManager.ins.FireSkillEnemy();
                            }
                        }
                        else if (EnemyManager.ins.nameCreep == "Lich2Floor")
                        {
                            int magic = Random.Range(0, 2);

                            if (magic == 0)
                            {
                                EnemyManager.ins.PoisonSkillEnemy();
                            }
                            else if (magic == 1)
                            {
                                EnemyManager.ins.PoisonAndBleedSkillEnemy();
                            }
                        }
                        else if (EnemyManager.ins.nameCreep == "Lich3Floor")
                        {
                            int magic = Random.Range(0, 2);

                            if (magic == 0)
                            {
                                EnemyManager.ins.DeathHitSkillEnemy();
                            }
                            else if (magic == 1)
                            {
                                EnemyManager.ins.StunAndHitSkillEnemy();
                            }
                        }
                    }
                }
            }

            AddAttackAndSkillsToElite();
        }
    }

    public void EnemySimpleAttack()
    {
        currentAttack = EnemyManager.ins.attack - (defMain * EnemyManager.ins.attack / 100);
        healthMain -= currentAttack;

        //PlayerAnimation
        SpawnFightRoom.ins.Invoke("PlayPHurt", 0.5f);
        SkillsManager.ins.Invoke("PlayVFXReact", 0.5f);
        //Sound
        SoundsManager.ins.PlayPlayerReactSound();

        UIManager.ins.StatusPlayer($"[{currentAttack}]", "White");

        hodEnemy = false;
        hodPlayer = true;

        apC += 0.5f;
        float abc = 0.25f;

        if (healthMain <= 0 && !playerDead)
        {
            playerDead = true;
            Invoke(nameof(PlayerDead), apC);
        }
        else
        {
            EnemyManager.ins.ePoisonCount -= 1;
            EnemyManager.ins.eBleedCount -= 1;
            EnemyManager.ins.eFireCount -= 1;
            CheckParameters();

            if (EnemyManager.ins.ePoisonCount <= 0)
            {
                if (poisonparam <= EnemyManager.ins.poisonChance)
                {
                    Invoke(nameof(EnemyPoisonAttack), apC);
                    apC += abc;
                }
            }

            if (EnemyManager.ins.eBleedCount <= 0)
            {
                if (bloodparam <= EnemyManager.ins.bleedChance)
                {
                    Invoke(nameof(EnemyBleedAttack), apC);
                    apC += abc;
                }
            }

            if (EnemyManager.ins.eFireCount <= 0)
            {
                if (fireparam <= EnemyManager.ins.fireChance)
                {
                    Invoke(nameof(EnemyFireAttack), apC);
                    apC += abc;
                }
            }

            if (hodPlayer && !hodEnemy)
            {
                Invoke(nameof(ShowAttackPanel), apC);
            }
        }
    }

    public void EnemyCritAttack()
    {
        currentAttack = 3 * (EnemyManager.ins.attack - (defMain * EnemyManager.ins.attack / 100));
        healthMain -= currentAttack;

        hodEnemy = false;
        hodPlayer = true;
        apC = 0.5f;
        float abc = 0.25f;

        //PlayerAnimation
        SpawnFightRoom.ins.Invoke("PlayPHurt", apC);
        SkillsManager.ins.Invoke("PlayVFXReact", apC);
        apC += abc;
        //Sound 0-HitFlesh, 1-HitArmor, 2-Stun, 3-Block, 4-Crit, 5-Dodge, 6-Blood/Poison, 7-Fire, 8-Frozen
        SoundsManager.ins.PlayPlayerReactSound();
        SoundsManager.ins.PlaySkillSound(SkillSound.Crit);

        UIManager.ins.StatusPlayer(LocalizationManager.ins.Get("status_crit", currentAttack), "White");

        if (healthMain <= 0 && !playerDead)
        {
            playerDead = true;
            Invoke(nameof(PlayerDead), apC);
        }
        else
        {
            if (hodPlayer && !hodEnemy)
            {
                Invoke(nameof(ShowAttackPanel), apC);
            }
        }
    }

    public void EnemyStunAttack()
    {
        currentAttack = EnemyManager.ins.attack - (defMain * EnemyManager.ins.attack / 100);
        healthMain -= currentAttack;
        hodEnemy = true;
        hodPlayer = false;

        //PlayerAnimation
        SpawnFightRoom.ins.Invoke("PlayPHurt", 0.5f);
        SkillsManager.ins.Invoke("PlayVFXReact", 0.5f);
        //Sound 0-HitFlesh, 1-HitArmor, 2-Stun, 3-Block, 4-Crit, 5-Dodge, 6-Blood/Poison, 7-Fire, 8-Frozen
        SoundsManager.ins.PlayPlayerReactSound();
        SoundsManager.ins.PlaySkillSound(SkillSound.Stun);

        UIManager.ins.StatusPlayer(LocalizationManager.ins.Get("status_stun", currentAttack), "White");

        apC = 0.5f;

        if (healthMain <= 0 && !playerDead)
        {
            playerDead = true;
            Invoke(nameof(PlayerDead), apC);
        }
        else
        {
            Invoke(nameof(CheckPostUronaStunPlayer), apC);
        }
    }

    public void EnemyStunandCritAttack()
    {
        currentAttack = 3 * (EnemyManager.ins.attack - (defMain * EnemyManager.ins.attack / 100));
        healthMain -= currentAttack;
        hodEnemy = true;
        hodPlayer = false;

        //PlayerAnimation
        SpawnFightRoom.ins.Invoke("PlayPHurt", 0.5f);
        SkillsManager.ins.Invoke("PlayVFXReact", 0.5f);
        //Sound 0-HitFlesh, 1-HitArmor, 2-Stun, 3-Block, 4-Crit, 5-Dodge, 6-Blood/Poison, 7-Fire, 8-Frozen
        SoundsManager.ins.PlayPlayerReactSound();
        SoundsManager.ins.PlaySkillSound(SkillSound.Crit);
        SoundsManager.ins.PlaySkillSound(SkillSound.Stun);

        UIManager.ins.StatusPlayer(LocalizationManager.ins.Get("status_stunandcrit", currentAttack), "White");

        apC = 0.5f;

        if (healthMain <= 0 && !playerDead)
        {
            playerDead = true;
            Invoke(nameof(PlayerDead), apC);
        }
        else
        {
            Invoke(nameof(CheckPostUronaStunPlayer), apC);
        }
    }

    //0-Heal,1-Stun, 2-FinalHit, 3-React, 4-BloodCst, 5-PoisonCst, 6-FireCst, 7-FrozenCst PlayVFX
    //0-Blood, 1-Poison, 2-Fire, 3-Frost, 4-Block, 5-Evasion PlayStatusVFX
    public void EnemyPoisonAttack()
    {
        playerPoisonDuration = 2;
        EnemyManager.ins.ePoisonCount = 2;

        //PlayerAnimation
        SpawnFightRoom.ins.PlayPHurt();
        SkillsManager.ins.PlayStatusVFX(1);
        //Sound 0-HitFlesh, 1-HitArmor, 2-Stun, 3-Block, 4-Crit, 5-Dodge, 6-Blood/Poison, 7-Fire, 8-Frozen
        SoundsManager.ins.PlayPlayerReactSound();

        UIManager.ins.StatusPlayer(LocalizationManager.ins.Get("status_poison"), "Green");
    }

    public void EnemyBleedAttack()//infa nakinuli li bleed
    {
        playerBleedDuration = 2;
        EnemyManager.ins.eBleedCount = 2;

        //PlayerAnimation
        SpawnFightRoom.ins.PlayPHurt();
        SkillsManager.ins.PlayStatusVFX(0);
        //Sound 0-HitFlesh, 1-HitArmor, 2-Stun, 3-Block, 4-Crit, 5-Dodge, 6-Blood/Poison, 7-Fire, 8-Frozen
        SoundsManager.ins.PlayPlayerReactSound();

        UIManager.ins.StatusPlayer(LocalizationManager.ins.Get("status_bleed"), "Red");
    }

    public void EnemyFireAttack()
    {
        playerFireDuration = 2;
        EnemyManager.ins.eFireCount = 2;

        //PlayerAnimation
        SpawnFightRoom.ins.PlayPHurt();
        SkillsManager.ins.PlayStatusVFX(2);
        //Sound 0-HitFlesh, 1-HitArmor, 2-Stun, 3-Block, 4-Crit, 5-Dodge, 6-Blood/Poison, 7-Fire, 8-Frozen
        SoundsManager.ins.PlayPlayerReactSound();

        UIManager.ins.StatusPlayer(LocalizationManager.ins.Get("status_fire"), "Yellow");
    }

    public void EnemyFrozenAttack()
    {
        currentAttack = EnemyManager.ins.attack - (defMain * EnemyManager.ins.attack / 100);
        healthMain -= currentAttack;

        hodEnemy = true;
        hodPlayer = false;

        //PlayerAnimation
        SpawnFightRoom.ins.PlayPHurt();
        SkillsManager.ins.PlayStatusVFX(3);
        SkillsManager.ins.Invoke("StopVFXFrozenStatus", 2);
        //Sound 0-HitFlesh, 1-HitArmor, 2-Stun, 3-Block, 4-Crit, 5-Dodge, 6-Blood/Poison, 7-Fire, 8-Frozen
        SoundsManager.ins.PlayPlayerReactSound();
        SoundsManager.ins.PlaySkillSound(SkillSound.Frozen);

        UIManager.ins.StatusPlayer(LocalizationManager.ins.Get("status_frost", currentAttack), "Blue");

        apC = 0.5f;

        if (healthMain <= 0 && !playerDead)
        {
            playerDead = true;
            Invoke(nameof(PlayerDead), apC);
        }
        else
        {
            Invoke(nameof(CheckPosturonaFrozenPlayer), apC);
        }
    }


    #endregion

    #region ENEMY DEFENCE
    public void CheckEnemyEvasionandBlock()
    {
        CheckParameters();

        if (evasionparam <= EnemyManager.ins.evasionChance)//esli enemy uvernulsya
        {
            EnemyEvasion();
        }
        else if (blockparam <= EnemyManager.ins.blockchance)
        {
            EnemyBlock();
        }
        else//esli player popal
        {
            if (hodPlayer && !hodEnemy)
            {
                AttackPlayerToEnemy();
            }
        }
    }

    public void EnemyEvasion()
    {
        //Sound 0-HitFlesh, 1-HitArmor, 2-Stun, 3-Block, 4-Crit, 5-Dodge, 6-Blood/Poison, 7-Fire, 8-Frozen
        SoundsManager.ins.PlaySkillSound(SkillSound.Dodge);

        hodPlayer = false;
        hodEnemy = true;

        UIManager.ins.StatusEnemy(LocalizationManager.ins.Get("status_evasion"), "White");

        if (pPoisonCount <= 0)
        {
            pPoisonCount = 2;
        }

        if (pBleedCount <= 0)
        {
            pBleedCount = 2;
        }

        if (pFireCount <= 0)
        {
            pFireCount = 2;
        }

        if (hodEnemy && !hodPlayer)
        {
            CheckPostUronaEnemy();
        }
    }

    public void EnemyBlock()
    {
        //Sound 0-HitFlesh, 1-HitArmor, 2-Stun, 3-Block, 4-Crit, 5-Dodge, 6-Blood/Poison, 7-Fire, 8-Frozen
        SoundsManager.ins.PlaySkillSound(SkillSound.Block);

        hodPlayer = false;
        hodEnemy = true;

        UIManager.ins.StatusEnemy(LocalizationManager.ins.Get("status_block"), "White");

        if (pPoisonCount <= 0)
        {
            pPoisonCount = 2;
        }

        if (pBleedCount <= 0)
        {
            pBleedCount = 2;
        }

        if (pFireCount <= 0)
        {
            pFireCount = 2;
        }

        if (hodEnemy && !hodPlayer)
        {
            CheckPostUronaEnemy();
        }
    }

    #endregion

    #region PLAYER ATTACK
    //PlayerAttack
    public void AttackPlayerToEnemy()
    {
        if (stunparam <= stunchanceMain)//chek Stun
        {
            if (critparam <= critchanceMain)//Stun and Crit
            {
                PlayerStunandCritAttack();
            }
            else//only Stun
            {
                PlayerStunAttack();
            }
        }
        else
        {
            if (critparam <= critchanceMain)//check crit
            {
                PlayerCritAttack();
            }
            else//simple attack
            {
                PlayerSimpleAttack();
            }
        }
    }

    public void PlayerSimpleAttack()
    {
        //Animation
        EnemyManager.ins.enemyGetHitTrue = true;
        SkillsManager.ins.PlayVFXEnemyReact();
        //Sound 
        SoundsManager.ins.PlayEnemyReactSound();
        //SkillSound

        currentAttack = attackMain - (attackMain * EnemyManager.ins.defence / 100);//?????
        EnemyManager.ins.health -= currentAttack;

        UIManager.ins.StatusEnemy($"[{currentAttack}]", "White");

        hodPlayer = false;
        hodEnemy = true;

        if (EnemyManager.ins.health <= 0 && !EnemyManager.ins.enemyDead)
        {
            EnemyManager.ins.enemyDead = true;
            Invoke(nameof(EnemyDead), 0.5f);
        }
        else
        {
            apC = 0.5f;
            float abc = 0.25f;

            pPoisonCount -= 1;
            pBleedCount -= 1;

            if (pPoisonCount <= 0)
            {
                if (poisonparam <= poisonchanceMain)
                {
                    Invoke("PlayerPoisonAttack", apC);
                    apC += abc;
                }
            }

            if (pBleedCount <= 0)
            {
                if (bloodparam <= bleedchanceMain)
                {
                    Invoke(nameof(PlayerBleedAttack), apC);
                    apC += abc;
                }
            }

            if (hodEnemy && !hodPlayer)
            {
                Invoke(nameof(CheckPostUronaEnemy), apC);
            }

        }
    }

    public void PlayerCritAttack()
    {
        //Animation
        EnemyManager.ins.enemyGetHitTrue = true;
        SkillsManager.ins.PlayVFXEnemyReact();
        //Sound        
        SoundsManager.ins.PlayEnemyReactSound();
        SoundsManager.ins.PlaySkillSound(SkillSound.Crit);
        //0-HitFlesh, 1-HitArmor, 2-Stun, 3-Block, 4-Crit, 5-Dodge,       

        currentAttack = 3 * (attackMain - (attackMain * EnemyManager.ins.defence / 100));//?????
        EnemyManager.ins.health -= currentAttack;

        UIManager.ins.StatusEnemy(LocalizationManager.ins.Get("status_crit", currentAttack), "White");

        UIManager.ins.GeneratePlayerPhrase("Crit");

        hodPlayer = false;
        hodEnemy = true;

        if (EnemyManager.ins.health <= 0 && !EnemyManager.ins.enemyDead)
        {
            EnemyManager.ins.enemyDead = true;
            Invoke(nameof(EnemyDead), 0.5f);
        }
        else if (!hodPlayer && hodEnemy)
        {
            CheckPostUronaEnemy();
        }
    }

    public void PlayerStunandCritAttack()
    {
        //Animation
        EnemyManager.ins.enemyGetHitTrue = true;
        SkillsManager.ins.PlayVFXEnemyReact();
        //Sound        
        SoundsManager.ins.PlayEnemyReactSound();
        SoundsManager.ins.PlaySkillSound(SkillSound.Crit);
        SoundsManager.ins.PlaySkillSound(SkillSound.Stun);
        //0-HitFlesh, 1-HitArmor, 2-Stun, 3-Block, 4-Crit, 5-Dodge,

        currentAttack = 3 * (attackMain - (attackMain * EnemyManager.ins.defence / 100));//?????
        EnemyManager.ins.health -= currentAttack;

        hodPlayer = false;
        hodEnemy = true;

        UIManager.ins.StatusEnemy(LocalizationManager.ins.Get("status_stunandcrit", currentAttack), "White");

        if (EnemyManager.ins.rankEnemy == "Elite" || EnemyManager.ins.rankEnemy == "Boss")
        {
            GumeManager.ins.DestroyAllStatusPics();
            EnemyManager.ins.pullEnemyAttacks.Remove(EnemyManager.ins.pullEnemyAttacks[EnemyManager.ins.skillIndex]);
            PlayerManager.ins.AddAttackAndSkillsToElite();
        }

        UIManager.ins.GeneratePlayerPhrase("Crit");

        apC = 0.5f;

        if (EnemyManager.ins.health <= 0 && !EnemyManager.ins.enemyDead)
        {
            EnemyManager.ins.enemyDead = true;
            Invoke(nameof(EnemyDead), apC);
        }
        else if (!hodPlayer && hodEnemy)
        {
            Invoke(nameof(CheckPostUronaStunEnemy), apC);
        }
    }

    public void PlayerStunAttack()
    {
        //Animation
        EnemyManager.ins.enemyGetHitTrue = true;
        SkillsManager.ins.PlayVFXEnemyReact();
        //Sound        
        SoundsManager.ins.PlayEnemyReactSound();
        SoundsManager.ins.PlaySkillSound(SkillSound.Stun);
        //0-HitFlesh, 1-HitArmor, 2-Stun, 3-Block, 4-Crit, 5-Dodge,

        currentAttack = attackMain - (attackMain * EnemyManager.ins.defence / 100);
        EnemyManager.ins.health -= currentAttack;

        hodPlayer = false;
        hodEnemy = true;

        UIManager.ins.StatusEnemy(LocalizationManager.ins.Get("status_stunandcrit", currentAttack), "White");

        if (EnemyManager.ins.rankEnemy == "Elite" || EnemyManager.ins.rankEnemy == "Boss")
        {
            GumeManager.ins.DestroyAllStatusPics();
            EnemyManager.ins.pullEnemyAttacks.Remove(EnemyManager.ins.pullEnemyAttacks[EnemyManager.ins.skillIndex]);
            AddAttackAndSkillsToElite();
        }

        apC = 0.5f;

        if (EnemyManager.ins.health <= 0 && !EnemyManager.ins.enemyDead)
        {
            EnemyManager.ins.enemyDead = true;
            Invoke(nameof(EnemyDead), apC);
        }
        else if (!hodPlayer && hodEnemy)
        {
            Invoke(nameof(CheckPostUronaStunEnemy), apC);
        }
    }

    //Enemy Skills Animation
    //0-Stun, 1-FinalHit, 2-React, 3-BloodCst, 4-PoisonCst, 5-FireCst, 6-FrozenCst - Cast
    //0-Blood, 1-Poison, 2-Fire, 3-Frost, 4-Evasion - Statuses    
    public void PlayerPoisonAttack()
    {
        enemyPoisonDuration = 2;
        pPoisonCount = 2;

        //Animation
        EnemyManager.ins.enemyGetHitTrue = true;//animation enemy hurt  
        SkillsManager.ins.PlayEnemyStatusVFX(1);
        //Sound        
        SoundsManager.ins.PlayEnemyReactSound();

        UIManager.ins.StatusEnemy(LocalizationManager.ins.Get("status_poison"), "Green");
    }

    public void PlayerBleedAttack()//infa nakinuli li bleed
    {
        enemyBleedDuration = 2;
        pBleedCount = 2;

        //Animation
        EnemyManager.ins.enemyGetHitTrue = true;//animation enemy hurt  
        SkillsManager.ins.PlayEnemyStatusVFX(0);
        //Sound        
        SoundsManager.ins.PlayEnemyReactSound();

        UIManager.ins.StatusEnemy(LocalizationManager.ins.Get("status_bleed"), "Red");
    }

    public void PlayerFireBombAttack()//infa nakinuli li fire
    {
        enemyFireDuration = 2;
        pFireCount = 2;

        //Animation
        EnemyManager.ins.enemyGetHitTrue = true;//animation enemy hurt  
        SkillsManager.ins.PlayEnemyStatusVFX(2);
        //Sound        
        SoundsManager.ins.PlayEnemyReactSound();

        UIManager.ins.StatusEnemy(LocalizationManager.ins.Get("status_fire"), "Yellow");
    }

    public void PlayerFrostBombAttack()//infa nakinuli li frost
    {
        hodEnemy = true;
        hodPlayer = false;
        EnemyManager.ins.health -= frostattackMain;

        //Animation
        EnemyManager.ins.enemyGetHitTrue = true;//animation enemy hurt  
        SkillsManager.ins.PlayEnemyStatusVFX(3);
        SkillsManager.ins.Invoke("StopVFXFrozenEnemyStatus", 2);
        //Sound        
        SoundsManager.ins.PlayEnemyReactSound();
        SoundsManager.ins.PlaySkillSound(SkillSound.Frozen);


        UIManager.ins.StatusEnemy(LocalizationManager.ins.Get("status_frost", frostattackMain), "Blue");

        apC += 0.5f;
        Invoke("CheckPostUronaStunEnemy", apC);//**
    }
    #endregion

    #region PLAYER DEFENCE
    public void PlayerBlock()
    {
        hodEnemy = false;
        hodPlayer = true;

        EnemyManager.ins.enemyAttackTrue = true;//Dlya animations        
        //Sound 0-HitFlesh, 1-HitArmor, 2-Stun, 3-Block, 4-Crit, 5-Dodge, 6-Blood/Poison, 7-Fire, 8-Frozen
        SoundsManager.ins.PlaySkillSound(SkillSound.Block);

        UIManager.ins.StatusPlayer(LocalizationManager.ins.Get("status_block"), "White");

        if (EnemyManager.ins.ePoisonCount <= 0)
        {
            EnemyManager.ins.ePoisonCount = 2;
        }

        if (EnemyManager.ins.eBleedCount <= 0)
        {
            EnemyManager.ins.eBleedCount = 2;
        }

        if (EnemyManager.ins.eFireCount <= 0)
        {
            EnemyManager.ins.eFireCount = 2;
        }

        if (hodPlayer)
        {
            Invoke(nameof(ShowAttackPanel), 1);
        }
    }

    public void PlayerEvasion()
    {
        hodEnemy = false;
        hodPlayer = true;

        EnemyManager.ins.enemyAttackTrue = true;//Dlya animations       
        //Sound 0-HitFlesh, 1-HitArmor, 2-Stun, 3-Block, 4-Crit, 5-Dodge, 6-Blood/Poison, 7-Fire, 8-Frozen
        SoundsManager.ins.PlaySkillSound(SkillSound.Dodge);

        UIManager.ins.StatusPlayer(LocalizationManager.ins.Get("status_evasion"), "White");

        if (EnemyManager.ins.ePoisonCount <= 0)
        {
            EnemyManager.ins.ePoisonCount = 2;
        }

        if (EnemyManager.ins.eBleedCount <= 0)
        {
            EnemyManager.ins.eBleedCount = 2;
        }

        if (EnemyManager.ins.eFireCount <= 0)
        {
            EnemyManager.ins.eFireCount = 2;
        }

        if (hodPlayer)
        {
            Invoke(nameof(ShowAttackPanel), 1);
        }

    }

    #endregion

    #region FOR ENEMY SKILLS

    public void EnemyUron20()//skill
    {
        //Sound        
        SoundsManager.ins.PlaySkillSound(SkillSound.MagicCast);
        SoundsManager.ins.PlayPlayerReactSound();

        currentAttack = (int)System.Math.Round(maxhealthMain * 0.25f);
        healthMain -= currentAttack;

        hodEnemy = false;
        hodPlayer = true;

        UIManager.ins.StatusPlayer($"[{currentAttack}]", "White");
    }

    public void EnemyStunSkillAttack()//skill
    {
        //Sound        
        SoundsManager.ins.PlaySkillSound(SkillSound.MagicCast);
        SoundsManager.ins.PlayPlayerReactSound();

        currentAttack = EnemyManager.ins.attack - (defMain * EnemyManager.ins.attack / 100);
        healthMain -= currentAttack;
        hodEnemy = true;
        hodPlayer = false;

        UIManager.ins.StatusPlayer(LocalizationManager.ins.Get("status_stun", currentAttack), "White");
    }

    #endregion

    #endregion

    public void EnemyDead()
    {
        UIManager.ins.statusSpace.text = "";
        hodPlayer = false;
        hodEnemy = false;
        GumeManager.ins.fightOn = false;

        UIManager.ins.StatusEnemy(LocalizationManager.ins.Get("status_death"), "White");

        if (healthMain <= (30 * maxhealthMain) / 100)
        {
            //UIManager.ins.GeneratePlayerPhrase("LowHP");
            UIManager.ins.GeneratePlayerPhrase(LocalizationManager.ins.Get("LowHP"));
        }

        playerPoisonDuration = 0;
        playerBleedDuration = 0;
        playerFireDuration = 0;
        enemyPoisonDuration = 0;
        enemyBleedDuration = 0;
        enemyFireDuration = 0;

        EnemyManager.ins.enemyAttackTrue = false;
        EnemyManager.ins.enemyGetHitTrue = false;
        EnemyManager.ins.enemyDeadTrue = true;
        UIManager.ins.skillInfo.SetActive(false);

        SkillsManager.ins.exp += EnemyManager.ins.currentExp + EnemyManager.ins.bonusExp1 + EnemyManager.ins.bonusExp2 + EnemyManager.ins.bonusExp3 + startcharacterBonusExp;
        raidEnemy += 1;

        ExpInfo();
        HideAttackPanel();

        GumeManager.ins.DestroyAllStatusPics();
        GumeManager.ins.returnbut.SetActive(true);

        if (healthMain <= 0 && !playerDead)
        {
            playerDead = true;
            Invoke(nameof(PlayerDead), apC);
        }
    }

    public void EnemyDeadForPostUron()
    {
        if (EnemyManager.ins.health <= 0)
        {
            EnemyDead();
        }
        else
        {
            hodEnemy = true;
            hodPlayer = false;
            if (hodEnemy && !hodPlayer)
            {
                Invoke(nameof(AttackEnemyToPlayer), apC);
            }
        }


    }

    public void EnemyDeadForPostUronAndStun()
    {
        if (EnemyManager.ins.health <= 0)
        {
            EnemyDead();
        }
        else
        {
            hodEnemy = true;
            hodPlayer = false;
            if (hodEnemy && !hodPlayer)
            {
                Invoke(nameof(ShowAttackPanel), apC);
            }
        }
    }

    public void ExpInfo()
    {
        string abc = $"";
        abc = LocalizationManager.ins.Get("status_expinfo", EnemyManager.ins.currentExp + EnemyManager.ins.bonusExp1 + EnemyManager.ins.bonusExp2 + EnemyManager.ins.bonusExp3 + startcharacterBonusExp);

        UIManager.ins.StatusPlayer(abc, "White");
    }

    public void PlayerDead()//Game Over
    {
        Debug.Log("PlayerDeath");
        SpawnFightRoom.ins.CancelInvoke("PlayPHurt");
        SpawnFightRoom.ins.playerGetHurtTrue = false;
        GumeManager.ins.raidOn = false;
        GumeManager.ins.fightOn = false;
        GumeManager.ins.hitOn = false;
        hodPlayer = false;
        hodEnemy = false;
        GumeManager.ins.returnbut.SetActive(false);
        UIManager.ins.StatusPlayer(LocalizationManager.ins.Get("status_death"), "White");

        HideAttackPanel();
        //Player Dead Animation
        SpawnFightRoom.ins.PlayPDead();
        //Sound 0-MainMenu, 1-CampAmbient, 2-ForestAmbient,3-CaveAmbient, 4-TownAmbient, 5-TowerAmbient/Dung, 6-BattleMusic, 7-DeadMusic, 8-TavernMusic
        SoundsManager.ins.CrossfadeMusic(MusicTrack.DeadMusic, 0.5f);


        if (EnemyManager.ins.rankEnemy == "Elite")
        {
            Destroy(EnemyManager.ins.statusPicAttack);
        }

        if (GumeManager.ins.mapVarString == "cellars")
        {
            Invoke(nameof(ActiveDeadWindowCellar), 2);
        }
        else
        {
            Invoke(nameof(ActiveDeadWindow), 2);
        }
    }

    public void ActiveDeadWindow()
    {
        playerPoisonDuration = 0;
        playerBleedDuration = 0;
        playerFireDuration = 0;
        enemyPoisonDuration = 0;
        enemyBleedDuration = 0;
        enemyFireDuration = 0;
        GumeManager.ins.raidOn = false;

        GumeManager.ins.deadWindow.SetActive(true);
        GumeManager.ins.DestroyAllEnemies();
        MainMenuManager.ins.CloseLilBackMenuWindow();
        MainMenuManager.ins.camplilBackMenuPanel.SetActive(true);
        MainMenuManager.ins.downSwitchBut.SetActive(true);
        MainMenuManager.ins.upSwitchBut.SetActive(false);

        GumeManager.ins.CloseAllTabs();
        GumeManager.ins.CleanAllQuestsGolds();
        SkillsManager.ins.ObnulLevel();
        InventoryManager.ins.ObnulAllInvs();
        QuestsManager.ins.CleanJournal();
        MapLevelsManager.ins.DestroyAllMapRooms();
        SkillsManager.ins.DestroySkillPanels();
        CancelInvoke();
    }

    public void ActiveDeadWindowCellar()
    {
        playerPoisonDuration = 0;
        playerBleedDuration = 0;
        playerFireDuration = 0;
        enemyPoisonDuration = 0;
        enemyBleedDuration = 0;
        enemyFireDuration = 0;

        GumeManager.ins.endWindowCellar.SetActive(true);
        GumeManager.ins.raidLVLCellar.text = $"{MapLevelsManager.ins.raidCellarLVL}";
        MapLevelsManager.ins.SaveCellarFLoorLevel();
        MainMenuManager.ins.CloseLilBackMenuWindow();
        MainMenuManager.ins.camplilBackMenuPanel.SetActive(true);
        MainMenuManager.ins.downSwitchBut.SetActive(true);
        MainMenuManager.ins.upSwitchBut.SetActive(false);

        GumeManager.ins.DestroyAllEnemies();
        GumeManager.ins.CloseAllTabs();
        GumeManager.ins.CleanAllQuestsGolds();
        SkillsManager.ins.ObnulLevel();
        InventoryManager.ins.ObnulAllInvs();
        QuestsManager.ins.CleanJournal();
        MapLevelsManager.ins.DestroyAllMapRooms();
        SkillsManager.ins.DestroySkillPanels();
        CancelInvoke();
    }

    public void ReturnToGuild()
    {
        StoryManager.ins.PlayBlackPerehodFast();
        Invoke(nameof(ReturnToGuild0), 0.75f);
    }

    public void ReturnToGuild0()
    {
        SkillsManager.ins.CleanAllSkills();

        GumeManager.ins.deadWindow.SetActive(false);
        GumeManager.ins.returnbut.SetActive(false);
        GumeManager.ins.DestroyAllEnemies();
        GumeManager.ins.DestroyAllLiveEnemiesModels();
        SpawnFightRoom.ins.OffPlayerModel();
        GumeManager.ins.DestroyAllChests();
        SkillsManager.ins.DestroySkillPanels();
        UIManager.ins.playerHPPanel.SetActive(false);
        UIManager.ins.enemyHPPanel.SetActive(false);
        EnemyManager.ins.enemyDead = false;

        GumeManager.ins.objs[0].SetActive(true);
        GumeManager.ins.SwitchCameraM();
        //Sound 0-MainMenu, 1-CampAmbient, 2-ForestAmbient,3-CaveAmbient, 4-TownAmbient, 5-TowerAmbient/Dung, 6-BattleMusic, 7-DeadMusic
        SoundsManager.ins.PlayRandomCampMusic();

    }

    public void CheckParameters()
    {
        critparam = Random.Range(1, 101);
        stunparam = Random.Range(1, 101);
        evasionparam = Random.Range(1, 101);
        blockparam = Random.Range(1, 101);
        poisonparam = Random.Range(1, 101);
        bloodparam = Random.Range(1, 101);
        fireparam = Random.Range(1, 101);
        frozenparam = Random.Range(1, 101);
    }

    public void AddAttackAndSkillsToElite()
    {
        if (EnemyManager.ins.pullEnemyAttacks.Count > 0)
        {
            EnemyManager.ins.skillIndex = Random.Range(0, EnemyManager.ins.pullEnemyAttacks.Count);
            EnemyManager.ins.nameEnemyAttack = EnemyManager.ins.pullEnemyAttacks[EnemyManager.ins.skillIndex];
        }
        else
        {
            EnemyManager.ins.AddEliteEnemysAttacks();
            EnemyManager.ins.skillIndex = Random.Range(0, EnemyManager.ins.pullEnemyAttacks.Count);
            EnemyManager.ins.nameEnemyAttack = EnemyManager.ins.pullEnemyAttacks[EnemyManager.ins.skillIndex];
        }
    }

    public void ObnulPlayerCharac()
    {
        startcharacterHealth = 1; startcharacterDef = 1; startcharacterAttack = 1; startcharacterEvasionchance = 0; startcharacterCritchance = 0; startcharacterStunchance = 0; startcharacterBlockchance = 0;
        startcharacterBleedchance = 0; startcharacterBleedAttack = 1; startcharacterFirechance = 0; startcharacterFireAttack = 0; startcharacterPoisonchance = 0; startcharacterPoisonAttack = 0; startcharacterFrostchance = 0;
        startcharacterFrostAttack = 0; startcharacterBonusExp = 0; startcharacterBonusGold = 0; skillEvasionChance = 0; skillBlockChance = 0; skillDefence = 0; startdebuffbleedchance = 0;

        playerPoisonDuration = 0; playerBleedDuration = 0; playerFireDuration = 0; enemyPoisonDuration = 0; enemyBleedDuration = 0; enemyFireDuration = 0;
        pPoisonCount = 0; pBleedCount = 0; pFireCount = 0; pFrozenCount = 0;

        weapAttack = 0; weapbleedAttack = 0; weapbleedchance = 0; weapcritchance = 0; weapstunchance = 0; weapevasionchance = 0; weapdefencedebuff = 0;
        shieldDef = 0; shieldblockchance = 0; shieldmaxHealth = 0;
        helmDef = 0; helmblockchance = 0; helmevasionchance = 0; helmmaxHealth = 0;
        bodyDef = 0; bodyblockchance = 0; bodyevasionchance = 0; bodymaxHealth = 0;
        bootsDef = 0; bootsblockchance = 0; bootsevasionchance = 0; bootsmaxHealth = 0;
        ring1Attack = 0; ring1bleedAttack = 0; ring1bleedchance = 0; ring1critchance = 0; ring1stunchance = 0; ring1evasionchance = 0; ring1maxHealth = 0; ring1poisonAttack = 0; ring1fireAttack = 0; ring1frostAttack = 0;
        ring2Attack = 0; ring2bleedAttack = 0; ring2bleedchance = 0; ring2critchance = 0; ring2stunchance = 0; ring2evasionchance = 0; ring2maxHealth = 0; ring2poisonAttack = 0; ring2fireAttack = 0; ring2frostAttack = 0;
        amulAttack = 0; amulbleedattack = 0; amulbleedchance = 0; amulcritchance = 0; amulstunchance = 0; amulevasionchance = 0; amulmaxHealth = 0; amulpoisonattack = 0; amulfireattack = 0; amulfrostattack = 0;

        artAttack1 = 0; artDef1 = 0; artBlockChance1 = 0; artbleedattack1 = 0; artbleedchance1 = 0; artcritchance1 = 0; artstunchance1 = 0; artevasionchance1 = 0; artmaxHealth1 = 0; artpoisonattack1 = 0; artfireattack1 = 0; artfrostattack1 = 0;
        artAttack2 = 0; artDef2 = 0; artBlockChance2 = 0; artbleedattack2 = 0; artbleedchance2 = 0; artcritchance2 = 0; artstunchance2 = 0; artevasionchance2 = 0; artmaxHealth2 = 0; artpoisonattack2 = 0; artfireattack2 = 0; artfrostattack2 = 0;
        artAttack3 = 0; artDef3 = 0; artBlockChance3 = 0; artbleedattack3 = 0; artbleedchance3 = 0; artcritchance3 = 0; artstunchance3 = 0; artevasionchance3 = 0; artmaxHealth3 = 0; artpoisonattack3 = 0; artfireattack3 = 0; artfrostattack3 = 0;

        bonusGoldCoins1 = 0; bonusGoldCoins2 = 0; bonusGoldCoins3 = 0;
        EnemyManager.ins.bonusExp1 = 0; EnemyManager.ins.bonusExp2 = 0; EnemyManager.ins.bonusExp3 = 0;
    }

    public void HideAttackPanel()
    {
        SkillsManager.ins.attackPanel.SetActive(false);
        SkillsManager.ins.closedSkillsPanel.SetActive(false);
        UIManager.ins.skillInfo.SetActive(false);
    }

    public void ShowAttackPanel()
    {
        SkillsManager.ins.attackPanel.SetActive(true);
        SkillsManager.ins.closedSkillsPanel.SetActive(true);
        GumeManager.ins.hitOn = false;
        hodPlayer = true;
        hodEnemy = false;


        if (evasionSkill100)
        {
            skillEvasionChance = 0;
            evasionSkill100 = false;
            SkillsManager.ins.Invoke("StopVFXEvasionStatus", 1);
        }
        else if (blockSkill100)
        {
            skillBlockChance = 0;
            blockSkill100 = false;
            SkillsManager.ins.Invoke("StopVFXBlockStatus", 1);
        }
        else if (defenceSkill30)
        {
            skillDefence = 0;
            defenceSkill30 = false;
        }
        else if (defenceSkill40)
        {
            skillDefence = 0;
            defenceSkill40 = false;
        }
        else if (defenceSkill50)
        {
            skillDefence = 0;
            defenceSkill50 = false;
        }

        if (playerBleedDuration <= 0)
        {
            SkillsManager.ins.StopVFXStatus(0);
        }

        if (playerPoisonDuration <= 0)
        {
            SkillsManager.ins.StopVFXStatus(1);
        }

        if (playerFireDuration <= 0)
        {
            SkillsManager.ins.StopVFXStatus(2);
        }

        if (enemyBleedDuration <= 0)
        {
            SkillsManager.ins.StopVFXEnemyStatus(0);
        }

        if (enemyPoisonDuration <= 0)
        {
            SkillsManager.ins.StopVFXEnemyStatus(1);
        }

        if (enemyFireDuration <= 0)
        {
            SkillsManager.ins.StopVFXEnemyStatus(2);
        }

        if (EnemyManager.ins.rankEnemy == "Elite" || EnemyManager.ins.rankEnemy == "Boss")
        {
            if (EnemyManager.ins.statusPicAttack == null)
            {
                Invoke(nameof(GenerateStatusPic), 0.5f);
            }
        }

        if (healthMain <= 0 && !playerDead)
        {
            playerDead = true;
            hodPlayer = false;
            Invoke(nameof(PlayerDead), apC);
        }
    }

    public void GenerateStatusPic()
    {
        var stEliteBoss = GameObject.FindGameObjectWithTag("StatusPlace");


        if (EnemyManager.ins.nameEnemyAttack == "SimpleAttack")
        {
            EnemyManager.ins.statusPicAttack = Instantiate(UIManager.ins.statusCasualAttack, stEliteBoss.transform.position, UIManager.ins.statusCasualAttack.transform.rotation);
            EnemyManager.ins.statusPicAttack.transform.position = stEliteBoss.transform.position;
        }
        else if (EnemyManager.ins.nameEnemyAttack == "Skill")
        {
            EnemyManager.ins.statusPicAttack = Instantiate(UIManager.ins.statusSkillAttack, stEliteBoss.transform.position, UIManager.ins.statusSkillAttack.transform.rotation);
            EnemyManager.ins.statusPicAttack.transform.position = stEliteBoss.transform.position;
        }
    }


}
