create or replace function nbfilms (acteur idpersonne/type) 
	Return number is nb number (5) ;
	Begin 
		Select count (*) into nb 
		From roleFilm
		Where idpersonne = acteur ;
		Return nb ; 
	End nbfilms ;



CREATE OR REPLACE PROCEDURE afficher (acteur bdfilm.personne.idpersonne%type) is 
CURSOR c is
      select nomgenre,count(*) as nb from bdfilm.rolefilm
      natural join bdfilm.genrefilm
      natural join bdfilm.genre
      where idpersonne = acteur
      group by idgenre, nomgenre  ;
      
      begin 
        for rec in c loop
          DBMS_output.put_line(rec.nomgenre || rec.nb);
        end loop ;
        end afficher ;
/       
set serveroutput on ;       
        execute afficher (880);
            




Create or REPLACE PROCEDURE AfficherNom (nom VARCHAR)
is cursor c is 
select  dbfilm.personne.nomPersonne , dbfilm.personne.prenomPersonne ,dbfilm.personne.idpersonne 
from dbfilm.personne
natural join rolefilm 
where dbfilm.personne.nomPersonne  = nom;

begin 
    for ele in c loop 
        DBMS_OUTPUT.PUT_LINE ('Prénom : ' || ele.prenomPersonne || 'Nom : ' || ele.nomPersonne);
    afficher(ele.idpersonne);
 
    END loop;   
    END AfficherNom;


/
set serveroutput on ; 
    execute AfficherNom('Affleck');



Create or REPLACE PROCEDURE AfficherNom (nom VARCHAR)
is cursor c is 
select  dbfilm.personne.nomPersonne , dbfilm.personne.prenomPersonne ,dbfilm.personne.idpersonne 
from dbfilm.personne
natural join rolefilm 
where dbfilm.personne.nomPersonne  = nom;

begin 
    for ele in c loop 
        DBMS_OUTPUT.PUT_LINE ('Prénom : ' || ele.prenomPersonne || 'Nom : ' || ele.nomPersonne);
        DBMS_OUTPUT.PUT_LINE ('le nombre de film est :'||nbFilms(ele.idpersonne));
    afficher(ele.idpersonne);
 
    END loop;   
    END AfficherNom;


/
set serveroutput on ; 
    execute AfficherNom('Affleck');




Exercice  2:



CREATE OR REPLACE PROCEDURE ActeursDe (film dbfilm.film.idfilm%type)is 
cursor c is 
select dbfilm.personne.nompersonne, dbfilm.personne.prenompersonne,dbfilm.personne.idpersonne
from dbfilm.personne
natural join dbfilm.rolefilm
where dbfilm.film.idfilm = film;

begin 
    for ele in c loop
     DBMS_OUTPUT.PUT_LINE ('Prénom : ' || ele.prenomPersonne || 'Nom : ' || ele.nomPersonne);
     
END LOOP;     
END ActeursDe ;

/
set serveroutput on ;       
        execute ActeursDe(880);
            




        
    

