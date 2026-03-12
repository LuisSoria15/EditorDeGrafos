using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TreeView;

namespace EditordeGrafos
{
    public partial class DFS : BaseGrafos
    {
        public DFS(Graph graph)
        {
            InitializeComponent();
            this.graphRef = graph;
            llenaCombo(graph, comboBox1);
            VaciaMatrizLista(graph);
            
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void CalculaRaiz_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem != null)
            {
                ImprimeListaEnTxtBox(graphRef, MuestraListaA);
                RecorridoDFS(graphRef);
            }
        }

        private void MuestraListaA_TextChanged(object sender, EventArgs e)
        {

        }

        //metodo para DFS
        // Método principal que inicia el recorrido
        private void RecorridoDFS(Graph graph)
        {
            List<bool> visitados = new List<bool>(new bool[graph.Count]);
            textBox2.Clear();

            if (comboBox1.SelectedItem == null) 
                return;

            string raizLet = comboBox1.SelectedItem.ToString();
            int indiceRaiz = ConvierteLetra(raizLet);

            textBox2.AppendText("Recorrido DFS: Raiz inicial: (" + raizLet + ")" + Environment.NewLine);

            // 1. Llamada inicial con la raíz seleccionada
            DFSRecursividad(indiceRaiz, visitados);

            // 2. Después de la primera pasada, revisamos si quedaron nodos huérfanos (componentes desconectados)
            for (int i = 0; i < graph.Count; i++)
            {
                if (!visitados[i])
                {
                    textBox2.AppendText(Environment.NewLine + "Raiz(" + graph[i].Name + ") -> ");
                    DFSRecursividad(i, visitados);
                }
            }
        }

        // Método recursivo
        private void DFSRecursividad(int indice, List<bool> visitados)
        {
            // Caso base
            if (indice < 0 || visitados[indice]) return;

            // Marcar como visitado y procesar
            visitados[indice] = true;
            textBox2.AppendText(graphRef[indice].Name + " ");

            // Explorar vecinos recursivamente
            for (int i = 0; i < graphRef.Count; i++)
            {
                // Si hay arista y el destino no ha sido visitado
                if (ListAdyacencia[indice][i] != 0 && !visitados[i])
                {
                    DFSRecursividad(i, visitados);
                }
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
