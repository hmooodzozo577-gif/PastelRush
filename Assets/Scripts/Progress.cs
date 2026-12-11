namespace Pastel {
[System.Serializable] public class Progress {
 public int Coins, Skin, Mask=3, Level, Hearts=4;
 public static readonly int[] Prices={0,0,50,75,100,120,150,200};
 public bool Owned(int i){return i>=0 && i<8 && (Mask&(1<<i))!=0;}
 public bool Purchase(int i){if(i<0||i>=8)return false;if(!Owned(i)){if(Coins<Prices[i])return false;Coins-=Prices[i];Mask|=1<<i;}Skin=i;return true;}
 public void Fall(){Hearts=System.Math.Max(0,Hearts-1);if(Hearts==0)Level=0;}
 public void NewRun(){Hearts=4;Level=0;}
}
}
