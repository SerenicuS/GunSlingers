namespace GunSlingers;

public partial class StartGame : Form
{

    private int _player_ammo = 0;
    private int _enemy_ammo = 0;
    private int turn = 0;
    private Boolean playerHasAmmo = false;
    public StartGame()
    {
        InitializeComponent();
        attach_button_listeners();
      
    }

    void attach_button_listeners()
    {
        shootButton.Click += shoot_gun;
        reloadButton.Click += reload_button;
        shieldButton.Click += shield_button;
    }

    void reload_button(object sender, EventArgs e)
    {
        playerAmmoCounter.Text = (++_player_ammo).ToString();
        
        playerActionDes.Text = "Reload";
        game_loop(0);
    }

    void shoot_gun(object sender, EventArgs e)
    {
        if (_player_ammo > 0)
        {
            playerAmmoCounter.Text = (--_player_ammo).ToString();
            playerHasAmmo = true;
        }
        else
        {
            playerHasAmmo = false;
        }
        
        playerActionDes.Text = "Shoot";
        game_loop(1);
    }

    void game_loop(int userMove)
    {
        
        turnCounter.Text = (++turn).ToString();
        int enemyChoice = enemy_move();
        check_decision(userMove, enemyChoice);
        
    }

    void check_decision(int userMove, int enemyMove)
    {
        if (userMove == 0 && enemyMove == 0 || userMove == 2 && enemyMove == 2 || userMove == 1 && enemyMove == 2
            || userMove == 2 && enemyMove == 1)
        {
            return;
        }
        
        if(userMove == 1 && enemyMove == 0)
        {
            if (playerHasAmmo)
            {
                win_condition(true);
            }
        }

        if (userMove == 1 && enemyMove == 1)
        {
            if (playerHasAmmo)
            {
                return;
            }

            win_condition(false);
        }
        
        if (userMove == 0 && enemyMove == 1)
        {
            win_condition(false);
        }
        
    }

    void win_condition(bool playerWin)
    {
        if (playerWin)
        {
            MessageBox.Show("YOU WIN!");

        }
        else
        {
            MessageBox.Show("YOU LOSE!");
        }

        Hide();
    }

    int enemy_move() // Basic
    {
        Random aiChoice = new Random();

        if (int.Parse(turnCounter.Text) == 1 || _enemy_ammo == 0)
        {
            enemy_reload();
            return 0;
        }

        switch (aiChoice.Next(0, 3))
        {
            case 0:
                enemy_reload();
                return 0;
            case 1:
                enemy_shoot();
                return 1;
            case 2:
                enemy_shield();
                return 2;
        }

        return 0;

    }

    void enemy_shoot()
    {
        enemyAmmoCounter.Text = (--_enemy_ammo).ToString();
        enemyActionDes.Text = "Shoot";
    }

    void enemy_shield()
    {
        enemyActionDes.Text = "Shield";
    }

    void enemy_reload()
    {
        enemyAmmoCounter.Text = (++_enemy_ammo).ToString();
        enemyActionDes.Text = "Reload";
    }

    void shield_button(object sender, EventArgs e)
    {
        playerActionDes.Text = "Shield";
        game_loop(2);
    }
    
}