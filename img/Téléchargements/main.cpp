#include <iostream>

using namespace std;

int main()
{   const int SUP = 10;
    const int MAXESSAIS = 4;
    int nD;
    int nM;




    cout<<"Donne-moi un nombre positif plus petit que 10 ";
    cin >> nD;




     for(int c = 1 ;c<=MAXESSAIS ; ++c)
    {
       cout<<endl;
       cout <<"Bien. Maintenant donne-moi un multiple de "<<nD<<" : ";
       cin >> nM;
       if ( c == 4 and nM%nD !=0)
       {
           cout<<"Dommage, "<<nM<<" n'est toujours pas un multiple de "<<nD<<". Relance le programme quand tu voudras rejouer !"<<endl;
           break;
       }


       if (nM%nD == 0)
       {
           cout <<"Bravo ! Tu as trouvé un multiple de "<<nD<<" en "<<c<<" essais."<<endl;
           break;
       }


       else
       {
           cout<<nM<<" n'est pas un multiple de "<<nD<<". Essaie encore :"<<endl;
       }




    }
}
