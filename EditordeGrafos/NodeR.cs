using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EditordeGrafos{
    [Serializable()]

    public class NodeR{
        private bool visited;
        private string name;
        private NodeP up;//up es para saber a que nodo pertenece esta relacion

        // atributos de la clase
        public string Name{ 
            get { return name; } 
            set { name = value; } 
        }
        public NodeP Up{
            get { return up; }
        }
        public bool Visited{ 
            get { return visited; } 
            set { visited = value; } 
        }
        // constructor de la clase
        public NodeR(NodeP np, string nam){
            up = np;
            visited = false;
            name = nam;
        }
    }
}
