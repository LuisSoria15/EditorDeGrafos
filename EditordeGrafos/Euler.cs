using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EditordeGrafos
{
    public partial class Euler : BaseGrafos
    {
        public Euler(Graph graph)
        {
            InitializeComponent();
            this.graphRef = graph;
            VaciaMatrizLista(graph);
            LlenaDataGridAdyacencia();
            llenaDataGridGrados();
            muestrRecorrido();
            CompruebaCircuitoCamino();
        }


        public void LlenaDataGridAdyacencia()
        {
            dataGridView2.Columns.Clear();
            dataGridView2.Rows.Clear();

            for (int i = 0; i < graphRef.Count; i++)
            {
                dataGridView2.Columns.Add(graphRef[i].Name, graphRef[i].Name);
            }

            for (int i = 0; i < graphRef.Count; i++)
            {
                object[] valores = new object[graphRef.Count];

                for (int j = 0; j < graphRef.Count; j++)
                {
                    valores[j] = ListAdyacencia[i][j];
                }

                int rows = dataGridView2.Rows.Add(valores);

                dataGridView2.Rows[rows].HeaderCell.Value = graphRef[i].Name;
            }
            dataGridView2.RowHeadersVisible = true;
            dataGridView2.AutoResizeRowHeadersWidth(DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders);
            // Ajusta las celdas al tamaño mínimo necesario
            dataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

            // Quita la fila vacía del final
            dataGridView2.AllowUserToAddRows = false;
        }

        public void llenaDataGridGrados()
        {
            dataGridView1.Columns.Clear();
            dataGridView1.Rows.Clear();
            dataGridView1.Columns.Add("Nodo", "Nodo");
            dataGridView1.Columns.Add("GradoIn", "GradoIn");
            dataGridView1.Columns.Add("GradoOut", "GradoOut");
            for (int i = 0; i < graphRef.Count; i++)
            {
                int gradoIn = ObtenerGradoEntrada(i, graphRef);
                int gradoEx = ObtenerGradoSalida(i, graphRef);
                dataGridView1.Rows.Add(graphRef[i].Name, gradoIn, gradoEx);
            }
            // Ajusta las celdas al tamaño mínimo necesario
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            // Quita la fila vacía del final
            dataGridView1.AllowUserToAddRows = false;

            dataGridView1.Columns["GradoIn"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridView1.Columns["GradoOut"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }

        //para saber si son cricuitos o caminos hay que recordar los teoremas en eules
        //teorema 1: un grafo no dirigido tiene un circuito euleriano si y solo si es conexo y cada vértice tiene grado par
        //teorema 2: un grafo no dirigido tiene un camino euleriano si y solo si es conexo y exactamente dos vértices tienen grado impar
        //teorema 3: un grafo dirigido tiene un circuito euleriano si y solo si es conexo y cada vértice tiene el mismo grado de entrada que de salida
        public void CompruebaCircuitoCamino()
        {

            //aqui pdria hacer antes de todo una comprobacion si el grafo es diconexo o no,
            //pero para eso necesito implementar un metodo de recorrido por anchura o profundidad,
            //y como no se si el grafo es dirigido o no, lo dejare para despues, por ahora solo comprobare
            //los grados de entrada y salida de cada nodo para determinar si tiene circuito o camino euleriano


            int EsPar = 0;
            int EsImpar = 0;    
            //para grafos no dirigidos
            if (!graphRef.EdgeIsDirected)
            {
                for (int i = 0; i < graphRef.Count; i++)
                {
                    int gradoIn = ObtenerGradoEntrada(i, graphRef);
                    if(gradoIn % 2 ==0)
                    {
                        EsPar++;
                    }
                }
                if (EsPar == graphRef.Count)
                {
                    LabelCircuitoCamino.Text = " un circuito euleriano";
                    label4.Text = "Recorrido con circuito:";
                }
                else if (EsPar == graphRef.Count - 2)
                {
                    LabelCircuitoCamino.Text = " un camino euleriano";
                    label4.Text = "Recorrido con camino:";

                }
                else
                {
                    LabelCircuitoCamino.Text = " no tiene ni circuito ni camino euleriano";
                    label4.Text = "Suponiendo recorrido sin circuito ni camino:";
                }
            }
            //para grafos dirigidos
            else if (graphRef.EdgeIsDirected)
            {
                for (int i = 0; i < graphRef.Count; i++)
                {
                    int gradoIn = ObtenerGradoEntrada(i, graphRef);
                    int gradoOut = ObtenerGradoSalida(i, graphRef);
                    if (gradoIn == gradoOut)
                    {
                        EsPar++;
                    }
                }
                if (EsPar == graphRef.Count)
                {
                    LabelCircuitoCamino.Text = " un circuito euleriano";
                    label4.Text = "Recorrido con circuito:";
                }
                else if (EsPar == graphRef.Count - 2)
                {
                    LabelCircuitoCamino.Text = " un camino euleriano";
                    label4.Text = "Recorrido con camino:";
                }
                else
                {
                    LabelCircuitoCamino.Text = " no tiene ni circuito ni camino euleriano";
                    label4.Text = "Suponiendo recorrido sin circuito ni camino:";
                }
            }
        }

        public void muestrRecorrido()
        {
            if (graphRef.Count == 0) return;

            int startNode = 0;
            bool esCircuito = true; // Asumimos que es circuito hasta demostrar lo contrario

            // 1. Buscar si hay nodos impares (Camino Euleriano)
            for (int i = 0; i < graphRef.Count; i++)
            {
                if (!graphRef.EdgeIsDirected && ObtenerGradoEntrada(i, graphRef) % 2 != 0)
                {
                    startNode = i;
                    esCircuito = false;
                    break;
                }
                if (graphRef.EdgeIsDirected && ObtenerGradoSalida(i, graphRef) > ObtenerGradoEntrada(i, graphRef))
                {
                    startNode = i;
                    esCircuito = false; //Hay maas salidas que entradas es el inicio de un camino
                    break;
                }
            }
            //Si es un circuito perfecto, empezamos por el demaytr grado
            if (esCircuito)
            {
                int maxGrado = -1;
                for (int i = 0; i < graphRef.Count; i++)
                {
                    //Usamos ObtenerGradoEntrada asumiendo que te da el grado total en grafos no dirigidos
                    int gradoActual = ObtenerGradoEntrada(i, graphRef);

                    // Si encuentra un grado mayor, actualiza el nodo de inicio. 
                    // Al usar solo ">", en caso de empate se quedará con el primero que encontr
                    if (gradoActual > maxGrado)
                    {
                        maxGrado = gradoActual;
                        startNode = i;
                    }
                }
            }
            //Copia rápida de la matriz de adyacencia
            var tempAdj = ListAdyacencia.Select(row => new List<int>(row)).ToList();

            // Algoritmo de Hierholzer
            List<string> path = new List<string>();
            Stack<int> stack = new Stack<int>();
            stack.Push(startNode);

            while (stack.Count > 0)
            {
                int u = stack.Peek();

                // Busca el primer nodo vecino disponible
                int v = tempAdj[u].FindIndex(val => val > 0);

                if (v != -1) // Si encontró una arista
                {
                    tempAdj[u][v]--;
                    if (!graphRef.EdgeIsDirected)
                    {
                        tempAdj[v][u]--;
                    }
                    stack.Push(v);
                }
                else //se quedó sin caminos saca de la pila
                {
                    path.Add(graphRef[stack.Pop()].Name);
                }
            }

            //invertir la ruta y mostrarla
            path.Reverse();
            if (graphRef.EdgeIsDirected)
            {
                LabelRecorrido.Text = string.Join("->", path);
            }
            else
            {
                LabelRecorrido.Text = string.Join("-", path);
            }
        }

    }
}