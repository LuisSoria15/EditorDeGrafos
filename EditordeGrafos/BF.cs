using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

//Esta clase hace recorrido por anchura

namespace EditordeGrafos
{
    
    public partial class BF : BaseGrafos
    {
        public BF(Graph graph)
        {
            InitializeComponent();
            this.graphRef = graph;
            llenaCombo(graph, comboBox1);
            VaciaMatrizLista(graph);
        }

        //este metodo hace el recorrido por anchura, primero se marca la raiz seleccionada por el usuario,
        //despues se recorren los nodos adyacentes a esa raiz, y asi sucesivamente hasta que se hayan visitado todos los nodos del grafo
        private void RecorridoBFS(Graph graph)
        {
            List<bool> visitados = new List<bool>(new bool[graph.Count]);
            Queue<int> cola = new Queue<int>();

            if (comboBox1.SelectedItem == null) return;

            string RaizLet = comboBox1.SelectedItem.ToString();
            textBox2.Text = "Recorrido BFS:" + Environment.NewLine;
            //aqui se muestra la raiz seleccionada por el usuario, solo la primera vez,
            //despues se muestra el resto de las raices que no han sido visitadas
            textBox2.AppendText("Raiz" + $"({RaizLet})" + " -> ");

            int raizSeleccionada = ConvierteLetra(RaizLet);
            ProcesarComponente(raizSeleccionada, graph, visitados, cola);

            for (int i = 0; i < graph.Count; i++)
            {
                if (!visitados[i])
                {
                    textBox2.AppendText(Environment.NewLine + "Raiz" + $"({graph[i].Name})" + " -> ");
                    ProcesarComponente(i, graph, visitados, cola);
                }
            }
        }

        //y este metodo se encarga de procesar cada componente del grafo, es decir, cada vez que se encuentra un nodo no visitado,
        //se marca como visitado y se agregan sus nodos adyacentes a la cola para ser procesados posteriormente
        private void ProcesarComponente(int nodoInicio, Graph graph, List<bool> visitados, Queue<int> cola)
        {
            visitados[nodoInicio] = true;
            cola.Enqueue(nodoInicio);

            while (cola.Count > 0)
            {
                int nodoActual = cola.Dequeue();
                textBox2.AppendText(graph[nodoActual].Name + " ");

                for (int i = 0; i < graph.Count; i++)
                {
                    // Verificamos en ListAdyacencia si hay conexión
                    if (ListAdyacencia[nodoActual][i] != 0 && !visitados[i])
                    {
                        visitados[i] = true;
                        cola.Enqueue(i);
                    }
                }
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void CalculaRaiz_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem != null)
            {
                ImprimeListaEnTxtBox(graphRef, MuestraListaA);
                RecorridoBFS(graphRef);
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
