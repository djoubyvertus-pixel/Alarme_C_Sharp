// HB nov. 2023
// Premier exemple d'exception lancee dans un sous-programme
// et attrapee dans le main
#include<iostream>
using namespace std;

double inverse(double val);

int main() {
  double valeur;
  cout << "Debut du programme" << endl;
  try {  /// zone protegee : les exceptions lancees peuvent etre attrapees par ses catch
    cout << "Saisissez une valeur : ";
    cin >> valeur;
    cout << "Son inverse vaut " <<endl;
    cout << inverse(valeur)<< endl;
    cout << "instruction apres l'appel de inverse"<<endl;
  }
  catch(int) {
    cerr << "ERR : Division par zero"  << endl; // on peut récupérer la valeur de l'exception comme un paramètre (D)
  }
  cout << "Le programme peut continuer normalement" << endl;
  return 0;
}
/// retourne l'inverse de val, exception de type int et de valeur 2 si val==0
double inverse(double val){
  if(val==0) throw(2); /// arrete d'exécution de la fonction
  return 1/val;  /// pas de else
}
