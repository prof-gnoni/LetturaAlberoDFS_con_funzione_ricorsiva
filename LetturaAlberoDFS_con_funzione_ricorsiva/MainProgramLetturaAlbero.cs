using LabAlberoRicorsivoNoLinq;
using System;
using System.Collections.Generic;
using System.IO;

namespace LetturaAlberoDFS_con_funzione_ricorsiva
{

    class MainProgramLetturaAlbero
    {
        static void Main()
        {
            // Carichiamo le righe dal file albero.txt
            string path = "albero.txt";

            // Verifichiamo l'esistenza per evitare eccezioni banali
            if (!File.Exists(path))
            {
                File.WriteAllText(path, "A\n-B\n--C\n---E\n-F\n--G\n---H\n-I");
            }

            string[] righe = File.ReadAllLines(path);
            int indice = 0;

            try
            {
                // Partiamo dalla radice (A) al livello 0 [cite: 1]
                TreeNode radice = CostruisciRicorsivo(righe, ref indice, 0);

                Console.WriteLine("ALBERO CARICATO:");
                StampaDFS(radice, 0);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERRORE: {ex.Message}");
            }

            Console.ReadKey();
        }

        // Metodo per contare i trattini
        static int ContaTrattini(string riga)
        {
            int conteggio = 0;
            while (conteggio < riga.Length && riga[conteggio] == '-')
            {
                conteggio++;
            }
            return conteggio;
        }

        static TreeNode CostruisciRicorsivo(string[] linee, ref int indiceLinea, int livelloCorrente)
        {
            string rigaCorrente = linee[indiceLinea];
            int livTrovato = ContaTrattini(rigaCorrente);
            string nomeNodo = rigaCorrente.Substring(livTrovato).Trim();

            
            TreeNode nodo = new TreeNode(nomeNodo);
            indiceLinea++; // Passiamo alla riga successiva nel file

            
            while (indiceLinea < linee.Length)
            {
                int livelloSuccessivo = ContaTrattini(linee[indiceLinea]);

                if (livelloSuccessivo > livelloCorrente)
                {
                    // IF: È un figlio diretto (un trattino in più)
                    nodo.Nodes.Add(CostruisciRicorsivo(linee, ref indiceLinea, livelloCorrente + 1));
                }
                else if (livelloSuccessivo == livelloCorrente)
                {
                    // Usciamo dalla ricorsione per questo ramo
                    return nodo;
                }
                else // if (livelloSuccessivo < livelloCorrente)
                {
                    // ELSE IF: È un fratello o un parente di livello superiore
                    // Usciamo dalla ricorsione per questo ramo
                    return nodo;
                }
            }

            return nodo;
        }

        static void StampaDFS(TreeNode n, int liv)
        {
            // Indentazione manuale senza LINQ
            string spazio = "";
            for (int i = 0; i < liv; i++) spazio += "   ";

            Console.WriteLine($"{spazio}|-- {n.Name}");

            foreach (var f in n.Nodes)
            {
                StampaDFS(f, liv + 1);
            }
        }
    }
}