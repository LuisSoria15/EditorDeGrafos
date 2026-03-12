using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

//ahora esta clase funcionara como una base padre para las clases de recorrido por anchura y profundidad,
//ya que contiene metodos comunes que seran utilizados por ambas clases,
//como el metodo para vaciar la matriz de adyacencia, el metodo para convertir letras a indices,
//el metodo para llenar el combo box con los nodos del grafo, y el metodo para imprimir la lista de adyacencia en un text box

namespace EditordeGrafos
{
    // Esta clase hereda de Form y servirá como base para BFS, DFS, Tarjan, Euler y Hamilton
    public partial class BaseGrafos : Form
    {
        protected Graph graphRef;
        public List<List<int>> ListAdyacencia = new List<List<int>>();
        int sumaGradsumaGrad = 0;
        int sumaGrad = 0;
        int sumaGradTotal = 0;
        int exDegree = 0;



        // Métodos comunes que compartiran BF y DFS
        public void VaciaMatrizLista(Graph graph)
        {
            ListAdyacencia.Clear(); // Limpiar antes de llenar
            for (int j = 0; j < graph.Count; j++)
            {
                var auxiliar = new List<int>();
                for (int i = 0; i < graph.Count; i++) auxiliar.Add(0);
                ListAdyacencia.Add(auxiliar);
            }

            if (graph.Count > 0)
            {
                foreach (Edge Ar in graph.edgesList)
                {
                    int u = ConvierteLetra(Ar.Source.Name);
                    int v = ConvierteLetra(Ar.Destiny.Name);

                    if (!graph.EdgeIsDirected)
                    {
                        ListAdyacencia[u][v]++;
                        ListAdyacencia[v][u]++;
                    }
                    else
                    {
                        ListAdyacencia[u][v]++;
                    }
                }
            }
        }

        public int ConvierteLetra(string letra)
        {
            if (string.IsNullOrEmpty(letra)) return 0;
            if (int.TryParse(letra, out int index)) return index;
            return char.ToUpper(letra[0]) - 'A';
        }

        public void llenaCombo(Graph graph, ComboBox combo)
        {
            combo.Items.Clear();
            for (int i = 0; i < graph.Count; i++)
            {
                combo.Items.Add(graph[i].Name);
            }
        }

        protected void ImprimeListaEnTxtBox(Graph graph, TextBox txtBox)
        {
            txtBox.Clear();
            for (int i = 0; i < graph.Count; i++)
            {
                txtBox.AppendText(graph[i].Name + " : ");
                for (int j = 0; j < graph.Count; j++)
                {
                    if (ListAdyacencia[i][j] != 0)
                    {
                        for (int k = 0; k < ListAdyacencia[i][j]; k++)
                            txtBox.AppendText(graph[j].Name + " ");
                    }
                }
                txtBox.AppendText(Environment.NewLine);
            }
        }


        public int ObtenerGradoEntrada(int nodoIndex, Graph graph)
        {
            int sumaGrad = 0;

            if (!graph.EdgeIsDirected) // Para grafos NO dirigidos
            {
                for (int n = 0; n < graph.Count; n++) // Recorremos las filas de esa columna
                {
                    if (ListAdyacencia[n][nodoIndex] >= 1)
                    {
                        sumaGrad += ListAdyacencia[n][nodoIndex];

                        // Si es un bucle/oreja (diagonal principal), suma 1 extra
                        if (n == nodoIndex)
                            sumaGrad++;
                    }
                }
            }
            else // Para grafos DIRIGIDOS
            {
                for (int n = 0; n < graph.Count; n++)
                {
                    sumaGrad += ListAdyacencia[n][nodoIndex];
                }
            }

            return sumaGrad;
        }

        //este metodo se encarga de calcular los grados de salida
        //en los grafos dirigidos
        public int ObtenerGradoSalida(int nodoIndex, Graph graph)
        {
            int exDegree = 0;

            // Según tu lógica, esto solo aplica para grafos dirigidos
            if (graph.EdgeIsDirected)
            {
                for (int m = 0; m < graph.Count; m++) // Recorremos las columnas de esa fila
                {
                    if (ListAdyacencia[nodoIndex][m] >= 1)
                    {
                        exDegree += ListAdyacencia[nodoIndex][m];
                    }
                }
            }
            // Si no es dirigido, devolverá 0 (ya que en los no dirigidos no hay "salida" como tal, 
            // o el grado de salida es igual al de entrada).

            return exDegree;
        }


    }
}
