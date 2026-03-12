using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

//el codigo de este forms crea una lista de listas para crear la matriz de adyacencia
//y con esa matriz calcula los grados de entrada y salida de cada nodo
//tambien calcula el grado total del grafo y lo muestra en pantalla

namespace EditordeGrafos
{
    public partial class muestraGrados : Form
    {
        //la lista de lista es para crear la matriz de adyacencia
        public List<List<int>> ListAdyacencia = new List<List<int>>();
        //el auxiliar sirve para ir llenando la matriz
        public List<int> auxiliar = new List<int>();
        public string name;
        public List<int> inDegree = new List<int>();
        int sumaGrad = 0;
        int exDegree = 0;
        int sumaGradSal = 0;
        int sumaGradTotal = 0;
        int j = 65;

        //Aqui empieza el codigo de muestra de grados
        //tenemos el constructor de la clase muestraGrados
        //va a ir ejecutando todos eso metodos para obtener los grados
        public muestraGrados(Graph graph)
        {
            InitializeComponent();
            MuestraMatriz(graph);
            CalculaInDegree(graph);
            CalculaExDegree(graph);
            EsEspecial(graph);
            EsKn(graph);
            EsCn(graph);
            ImprimeGradoTotal(graph);
        }

        //este metodo se encarga de llenar la matriz de adyacencia
        //con los valores correspondientes dependiendo si es grafo dirigido o no
        public void MuestraMatriz(Graph graph)
        {
            for (int j = 0; j < graph.Count; j++)
            {
                auxiliar = new List<int>();
                for (int i = 0; i < graph.Count; i++)
                {
                    
                    auxiliar.Add(0);
                }
                ListAdyacencia.Add(auxiliar);
            }

            //aqui comprueba que haya aristas en el grafo
            if (graph.Count > 0)
            {
                foreach (Edge Ar in graph.edgesList)
                {
                    if (!graph.EdgeIsDirected)  //si el grafo no es dirigido
                    {
                        if (ConvierteLetra(Ar.Source.Name) == ConvierteLetra(Ar.Destiny.Name))  // Verificamos si es una oreja
                        {
                            ListAdyacencia[ConvierteLetra(Ar.Source.Name)][ConvierteLetra(Ar.Destiny.Name)] = 1; //agregamos un 1 a la matriz de adyacencia 
                            ListAdyacencia[ConvierteLetra(Ar.Destiny.Name)][ConvierteLetra(Ar.Source.Name)] = 1; //aqui tambien porque es no dirigido
                        }
                        else  //En caso de no cumplir lo anterior se trata de aristas que no estan conectadas al mismo nodo
                        {
                            ListAdyacencia[ConvierteLetra(Ar.Source.Name)][ConvierteLetra(Ar.Destiny.Name)]++;  //si no es oreja incrementamos en 1 el valor de la matriz
                            ListAdyacencia[ConvierteLetra(Ar.Destiny.Name)][ConvierteLetra(Ar.Source.Name)]++; //aqui tambien porque es no dirigido
                        }

                    }
                    else  // para los grafos dirigidos
                    {
                        if (ConvierteLetra(Ar.Source.Name) == ConvierteLetra(Ar.Destiny.Name))
                        {
                            ListAdyacencia[ConvierteLetra(Ar.Destiny.Name)][ConvierteLetra(Ar.Source.Name)] = 1;  //Si es oreja solo agregamos un 1 a la matriz 
                        }
                        else
                        {
                            ListAdyacencia[ConvierteLetra(Ar.Source.Name)][ConvierteLetra(Ar.Destiny.Name)]++;  // caso contrario, aumentamos en 1 el dato que ya tiene la matriz
                        }

                    }
                }
            }
        }

        //este metodo se encarga de calcular los grados de entrada
        //de cada nodo del grafo
        public void CalculaInDegree(Graph graph)
        {
            int n = 0;
            int m = 0;
            //esto es para grafos no dirigidos
            if (!graph.EdgeIsDirected)
            {

                for (m = 0; m < graph.Count; m++)  //Con estos ciclos recorremos la matriz de adyacencia 
                                                   //ciclo para recorrer las columnas
                {
                    sumaGrad = 0;//reseteamos la suma de los grados en cada iteracion de m

                    for (n = 0; n < graph.Count; n++)// ciclo para recorrer las filas
                    {
                        if (ListAdyacencia[n][m] >= 1 && !graph.EdgeIsDirected)  //checamos que el dato indexado en esa posicion sea mayor o
                                                                                 //igual a 1 y que no sea grafo dirigido 
                        {
                            sumaGrad = sumaGrad + ListAdyacencia[n][m];  //Si se cumple lo anterior en una variable vamos guardando la suma de los grados 
                            if (n == m) //Si n = m entonces se trata de una oreja y se le aumenta en 1 a la suma de los grados
                                sumaGrad++;
                        }

                    }
                    sumaGradTotal = sumaGradTotal + sumaGrad;  //Aqui vamos acumulando el grado de entrada para al final hacer la sumatoria y poder
                                                               //obtener el grado total del grafo
                    ImprimeInDegree(graph, m);  //se manda llamar a la funcion de impresion de los grados de entrada
                }


            }
            else  // Para grafos dirigidos
            {
                if (graph.EdgeIsDirected)
                {
                    for (m = 0; m < graph.Count; m++)  //Con estos ciclos recorremos la matriz de adyacencia 
                    {
                        sumaGrad = 0;  //reseteamos la suma de los grados en cada iteracion de m

                        for (n = 0; n < graph.Count; n++)
                        {

                            sumaGrad = sumaGrad + ListAdyacencia[n][m];
                        }
                        sumaGradTotal = sumaGradTotal + sumaGrad;
                        ImprimeInDegree(graph, m);
                    }
                }

            }
        }
        
        //este metodo se encarga de calcular los grados de salida
        //en los grafos dirigidos
        public void CalculaExDegree(Graph graph)
        {
            int n = 0;
            int m = 0;

            if (graph.EdgeIsDirected)  //Para sacar los grados de salida primero debe ser un grafo dirigido, con este condicional hacemos la validacion
            {
                for (n = 0; n < graph.Count; n++)  //Con estos ciclos recorremos la matriz de adyacencia 
                {
                    exDegree = 0;  //reseteamos la cuenta de grado cada que se ingresa a un nuevo nodo
                    for (m = 0; m < graph.Count; m++)
                    {
                        if (ListAdyacencia[n][m] >= 1)  //Si la matriz de adyacencia en esa posicion es mayor o igual a 1 vamos a incrementar el
                                                        //valor de InDegree en el arreglo en la posicion n,m
                            exDegree = exDegree + ListAdyacencia[n][m];
                    }
                    ImprimeExDegree(graph, n);
                }
            }
        }

        //este metodo se encarga de imprimir el grado total del grafo
        public void ImprimeGradoTotal(Graph graph)
        {
            gradoTotalG.Text = gradoTotalG.Text + " " + sumaGradTotal;
        }

        //este metodo se encarga de imprimir los grados de salida en grafos dirigidos
        public void ImprimeExDegree(Graph graph, int n)
        {
            muestraGradosSalida.Text = muestraGradosSalida.Text + " " + graph[n].Name + ": " + exDegree + "\r\n";
        }
        //este metodo se encarga de imprimir los grados de entrada en grafos dirigidos y no dirigidos
        public void ImprimeInDegree(Graph graph, int n)
        {
            muestraGradosIn.Text = muestraGradosIn.Text + " " + graph[n].Name + ": " + sumaGrad + "\r\n";
        }

        //metodo para saber si es pendiente o aislado
        //recorre la matriz de adyacencia y suma los valores de cada fila
        public void EsEspecial(Graph graph)
        {
            int n;
            int m;
            int sumatotal;
            //quiere decir que es no dirigido
            if (!graph.EdgeIsDirected)
            {
                //con los for anidados vamos a recorrer la matriz de adyacencia
                for (n = 0; n < graph.Count; n++)
                {
                    sumatotal = 0;
                    for (m = 0; m < graph.Count; m++)
                    {
                        if(ListAdyacencia[n][m] >= 1)
                        {
                            sumatotal = sumatotal + ListAdyacencia[n][m];
                        }
                    }
                    if (sumatotal == 1)
                    {
                        muestraNodosEspeciales.Text = muestraNodosEspeciales.Text + " " + graph[n].Name + ": Pendiente\r\n";
                    }
                    if(sumatotal == 0)
                    {
                        muestraNodosEspeciales.Text = muestraNodosEspeciales.Text + " " + graph[n].Name + ": Aislado\r\n";
                    }
                }
            }
        }

        public void EsKn(Graph graph)
        {
            int n;
            int m;
            int contador = 0;
            int contador2 = 0;

            for (n = 0; n < graph.Count; n++)
            {
                contador = 0;
                for (m = 0; m < graph.Count; m++)
                {
                    if (ListAdyacencia[n][m] == 1)
                    {
                        contador++;
                    }
                }
                if (contador == graph.Count - 1)
                {
                    contador2++;
                }
            }
            if(contador2 == graph.Count)
            {
                MuestraKn.Text = MuestraKn.Text + " El grafo es Kn\r\n";
                MuestraKn.Text = MuestraKn.Text + " El numero de nodos es: " + graph.Count + "\r\n";
                MuestraKn.Text = MuestraKn.Text + "Numero de grados de cada nodo: \r\n";
                //aqui tambien mostraremos los grados del grafo para verificar que si es Kn
                for (n = 0; n < graph.Count; n++)
                {
                    MuestraKn.Text = MuestraKn.Text + " " + graph[n].Name + ": " + (graph.Count - 1) + "\r\n";
                }
            }
            else
            {
                MuestraKn.Text = MuestraKn.Text + " El grafo no es Kn\r\n";
            }
        }

        public void EsCn(Graph graph)
        {
            int n;
            int m;
            int contador = 0;
            int contador2 = 0;

            for (n = 0; n < graph.Count; n++)
            {
                contador = 0;
                for (m = 0; m < graph.Count; m++)
                {
                    if (ListAdyacencia[n][m] == 1)
                    {
                        contador++;
                    }
                }
                if (contador == 2)
                {
                    contador2++;
                }
            }
            if (contador2 == graph.Count)
            {
                MuestraCn.Text = MuestraCn.Text + " El grafo es Cn\r\n";
                MuestraCn.Text = MuestraCn.Text + " El numero de nodos es: " + graph.Count + "\r\n";
                MuestraCn.Text = MuestraCn.Text + "Numero de grados de cada nodo: \r\n";
                //vamos a mostrar los grados de cada nodo para verificar que si es Cn
                for (n = 0; n < graph.Count; n++)
                {
                    MuestraCn.Text = MuestraCn.Text + " " + graph[n].Name + ": " + 2 + "\r\n";
                }
            }
            else
            {
                MuestraCn.Text = MuestraCn.Text + " El grafo no es Cn\r\n";
            }
        }

        //aqui convertimos las letras de los nodos a numeros para poder indexar la matriz de adyacencia
        //hola maestra, esta es una version mas corta que logre encontrar para convertir letras a numeros
        //por que me daba error con la otra que tenia
        public int ConvierteLetra(string letra)
        {
            //aqui solo comprueba si la letra esta vacia
            if (string.IsNullOrEmpty(letra))
            {
                return 0;
            }

            // Si el nombre ya es un número lo devuelve directamente
            //tryparse ya viene integrado en c#, es para los numeros
            if (int.TryParse(letra, out int index))
            {
                return index;
            }
            //esto es como lo que tenian los 24 ifs pero en una sola linea
            // 'A' - 'A' = 0
            return char.ToUpper(letra[0]) - 'A';
        }

        //todos los metodos siguientes son  eventos automaticos
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void muestraGradosSalida_TextChanged(object sender, EventArgs e)
        {

        }

        private void gradoTotalG_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void muestraNodosEspeciales_TextChanged(object sender, EventArgs e)
        {

        }

        private void MuestraKn_TextChanged(object sender, EventArgs e)
        {

        }

        private void MuestraCn_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void muestraGrados_Load(object sender, EventArgs e)
        {

        }
    }
}
