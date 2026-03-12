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


//Esta clase aplicara el algoritmo de Tarjan para recorrido por profundidad,
//este algoritmo se utiliza para encontrar componentes
//fuertemente conexas en un grafo dirigido, es decir,
//grupos de nodos que estan conectados entre si por caminos dirigidos,
//y no tienen conexiones con otros nodos
//fuera de ese grupo, el algoritmo de Tarjan utiliza una pila para mantener un
//seguimiento de los nodos visitados durante el recorrido por profundidad,
//y asigna a cada nodo un indice y un valor de bajo enlace para determinar
//si es parte de una componente fuertemente conexa o no

namespace EditordeGrafos
{
    //hereda de basegrafos para tener acceso a la matriz de adyacencia y otras funcionalidades comunes a los algoritmos de grafos
    //solo usamos un metodo, pero era necesario heredar de basegrafos para tener acceso a la matriz de adyacencia y otras funcionalidades
    //comunes a los algoritmos de grafos
    public partial class Tarjan : BaseGrafos
    {
        private int tiempo = 0;
        public List<List<NodeP>> todosLosSCC { get; private set; }
        public Tarjan(Graph graph)
        {
            InitializeComponent();
            this.graphRef = graph;//la referencia al grafo 
            VaciaMatrizLista(graph);
            todosLosSCC = new List<List<NodeP>>();//lista de listas para almacenar las componentes fuertemente conexas encontradas
                                                  //de tipo nodeP porque cada componente es una lista de nodos
        }
        
        //vamos a poner visitado en falso, disc en -1, low en -1, 
        //EnPila en falso y padre en NUL
        //Tambien tiempo en 0 y pila vacia para cada vertice del grafo
        private void TarjanAlg(Graph graph)
        {
            //el tipo var lo que hace es permitir que el compilador infiera el tipo de la
            //variable 'v' en cada iteración del bucle foreach,
            //y como graph hereda de list<NodeP>, el tipo de 'v' será NodeP, lo que nos permite acceder a
            //las propiedades y métodos de la clase NodeP para cada nodo del grafo durante el recorrido
            foreach (var v in graph) 
            {
                 v.Visited = false;
                 v.Degree = -1; // Usamos Degree como índice
                 v.DegreeIn = -1; // Usamos DegreeIn como lowlink por que no tenemos un campo específico para eso
                 v.DegreeEx = -1; // Usamos DegreeEx como padre por que no tenemos un campo específico para eso

                v.EnPila = false;//esta variable de EnPila fue agregada a la clase NodeP para marcar si un nodo esta actualmente en
                                 //la pila durante el recorrido por profundidad,
                                 //lo cual es importante para el algoritmo de Tarjan para determinar si un nodo ya ha sido procesado o no
            }
            tiempo = 0;
            //iniciamos la pila vacia
            Stack<NodeP> pila = new Stack<NodeP>();

            foreach (var v in graph)
            {
                //comprobamos si el nodo no ha sido visitado, si no lo ha sido, llamamos a TarjanDFS para ese nodo
                if (!v.Visited)
                {
                    TarjanDFS(v, pila);
                }
            }
        }

        //aqui se implementaria la logica del algoritmo de Tarjan, que incluye marcar el nodo actual como visitado,
        //asignar su indice y lowlink, agregarlo a la pila, y luego recorrer sus nodos adyacentes para actualizar su lowlink
        //y determinar si es parte de una componente fuertemente conexa o no
        private void TarjanDFS(NodeP v, Stack<NodeP> pila)
        {
            v.Visited = true;
            v.Degree = tiempo; // Asignamos el índice
            v.DegreeIn = tiempo; // Inicialmente, el lowlink es igual al índice
            tiempo++;
            pila.Push(v);
            v.EnPila = true;

            //esta lista de tipo nodeP se usa para almacenar los nodos adyacentes a 'v'
            //que se obtienen de la función ObtenerAdyacentes, que recorre la matriz de adyacencia para
            //encontrar los nodos conectados a 'v'
            List<NodeP> adyacentes = ObtenerAdyacentes(v);

            foreach (NodeP w in adyacentes)
            {
                if (!w.Visited)
                {
                    w.DegreeEx = v.Degree; // Asignamos el padre
                    //llamamos recursivamente a TarjanDFS para el nodo adyacente no visitado
                    TarjanDFS(w, pila);
                    v.DegreeIn = Math.Min(v.DegreeIn, w.DegreeIn);
                }
                else if (w.EnPila)
                {
                    v.DegreeIn = Math.Min(v.DegreeIn, w.Degree);
                }
            }

            //aqui es donde se definen las condiciones para identificar
            //una componente fuertemente conexa,
            //que es cuando el lowlink de un nodo es igual a su índice,
            if (v.DegreeIn == v.Degree)
            {
                List<NodeP> scc = new List<NodeP>();
                NodeP w;
                do
                {
                    w = pila.Pop();
                    w.EnPila = false;
                    scc.Add(w);
                } while (w != v);
                todosLosSCC.Add(scc);
            }

        }

        //nuestro metodo para obtener los nodos adyacentes a un nodo 'v' dado, utilizando la matriz de adyacencia del grafo
        //es de tipo List<NodeP> porque devuelve una lista de nodos adyacentes a 'v'
        private List<NodeP> ObtenerAdyacentes(NodeP v)
        {
            List<NodeP> adyacentes = new List<NodeP>();

            // 1. Obtenemos el índice numérico de nuestro nodo origen (ej. 'A' -> 0, 'B' -> 1)
            int u = ConvierteLetra(v.Name);

            // 2. Recorremos todas las columnas (posibles destinos) en la fila 'u' de la matriz
            for (int j = 0; j < graphRef.Count; j++)
            {
                // Si el valor es diferente de 0, significa que existe al menos una arista hacia el nodo 'j'
                if (ListAdyacencia[u][j] != 0)
                {
                    // 3. Obtenemos el objeto NodeP correspondiente al índice 'j' 
                    // Usamos el indexador de graphRef igual que lo hiciste en llenaCombo o ImprimeListaEnTxtBox
                    NodeP nodoDestino = graphRef[j];

                    adyacentes.Add(nodoDestino);
                }
            }
            //returneamos la lista de nodos adyacentes encontrados para el nodo 'v'
            return adyacentes;
        }

        //metodo para imprimir nuestro resultado de las componentes fuertemente conexas encontradas por el algoritmo de Tarjan,
        //mostrando cada componente y los nodos que la conforman
        public void imprimirSCC(System.Windows.Forms.TextBox textbox)
        {
            textbox.Clear();
            //esta comprobacion es para verificar si se encontraron componentes fuertemente conexas, si no se encontraron,
            //se muestra un mensaje indicando que no se encontraron componentes
            if (todosLosSCC == null || todosLosSCC.Count == 0)
            {
                textbox.AppendText("No se encontraron componentes");
                return;
            }

            textbox.AppendText("Componentes fuertemente conexas encontradas:" + Environment.NewLine);

            //vamos a recorrer la lsita de SCC encontradas
            for(int i = 0; i < todosLosSCC.Count; i++)
            {
                textbox.AppendText($"Componente {i + 1}: ");

                List<NodeP> scc = todosLosSCC[i];

                for(int j = 0; j < scc.Count; j++)
                {
                    textbox.AppendText(scc[j].Name);
                    if (j < scc.Count - 1)
                    {
                        textbox.AppendText(", ");
                    }
                }
                //lo mismo que \n, pero se usa esto mejor en c#
                textbox.AppendText(Environment.NewLine);
            }
        }

        //este solo es el boton para llamar a la funcion de tarjan
        private void CalculaRecorrido_Click(object sender, EventArgs e)
        {
            //usamos this en lugar de solo usar la referencia al grafo porque estamos dentro de la clase Tarjan,
            //y this se refiere a la instancia actual de la clase, lo que nos permite acceder a sus métodos y propiedades,
            //como el método TarjanAlg que implementa el algoritmo de Tarjan para encontrar las componentes fuertemente conexas en el grafo
            this.TarjanAlg(this.graphRef);

            this.imprimirSCC(this.textBox1);
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }

}
