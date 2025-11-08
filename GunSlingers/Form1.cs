namespace GunSlingers;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
        initialize_menu_buttons();
    }

    public void initialize_menu_buttons()
    {
        startMenuButton.Click += start_game;
        helpMenuButton.Click += help_game;
    }

    public void start_game(object sender, EventArgs e)
    {
        StartGame startGame = new StartGame();

        Hide();
        startGame.ShowDialog();
        Show();
    }

    public void help_game(object sender, EventArgs e)
    {
        
    }
}