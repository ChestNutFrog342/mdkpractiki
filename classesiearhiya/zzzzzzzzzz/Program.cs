using System;





class Game {
    public bool IUpdateable;
    public bool IRendertable;
    public bool ISwitchable;
    public bool IPauseable;
    public bool ISaveable;

         public Game(
  bool IUpdateable,
  bool  IRendertable,
  bool  ISwitchable,
  bool  IPauseable,
  bool  ISaveable) 
         {
        this.IUpdateable = IUpdateable;
        this.IRendertable = IRendertable;
        this.ISwitchable = ISwitchable;
        this.IPauseable = IPauseable;
        this.ISaveable = ISaveable;
    }
  public void WriteAll()
    {
        Console.WriteLine($"Updateable: {IUpdateable}");
        Console.WriteLine($"Rendertable: {IRendertable}");
        Console.WriteLine($"Switchable: {ISwitchable}");
        Console.WriteLine($"Pauseable: {IPauseable}");
        Console.WriteLine($"Saveable: {ISaveable}");
        Console.WriteLine();
    }
}

class Main : Game {
  
  public Main() : base(true, true, true, false, false) { }}
      
          class Process : Game {
  
  public Process() : base(true, true, true, true, true) { }
      
        }

    

    class Pause : Game {
  
 public Pause() : base(true, true, true, true, true) { }
      
        }

    class Inventory : Game {
  
  public Inventory() : base(true, true, true, false, false) { }
      
        }

    class Dialog : Game {
  
  public Dialog() : base(true, true, false, false, false) { }
      
        }

    class Program {
    static void Main() {
       
         Console.WriteLine("main menu");
        Main game1 = new Main();
        game1.WriteAll();
        Console.WriteLine("process");
         Process game2 = new Process();
        game2.WriteAll();
        Console.WriteLine("pause");
         Pause game3 = new Pause();
        game3.WriteAll();
        Console.WriteLine("Inventory");
         Inventory game4 = new Inventory();
        game4.WriteAll();
        Console.WriteLine("dialog");
        Dialog game5 = new Dialog();
        game5.WriteAll();
      
    }
}