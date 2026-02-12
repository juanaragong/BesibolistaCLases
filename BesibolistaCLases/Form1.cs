namespace BesibolistaCLases
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            //Creacion de una instancia(objeto) para acceder a los atributos y metodos de la clase
            //[Nombre de la clase] [identificador del objeto] = [new] [Beisbolista()]
            Beisbolistas beisbolista = new Beisbolistas();
            //Hacemos llamadas a los atributos de la clase (para accesar a sus propiedades)
            //[Objeto][.][identificador de la propiedad] [=] [control de donde sera leido]
            beisbolista.nombreBeisbolista = txtNombre.Text;
            beisbolista.posicion = cbPosiciones.Text;
            beisbolista.numeroJersey = int.Parse(txtnumJersey.Text);
            beisbolista.numeroHits = int.Parse(txtnumHits.Text);
            beisbolista.vecesBat = int.Parse(txtVecesBat.Text);

            //LLamada al metodo PorcentajeBateo()
            //[nombre del objeto][.][nombre del metodo]
            MessageBox.Show($"Porcenta de bateo es de: {beisbolista.PorcentajeBateo().ToString()}");

            ListViewItem fila = new ListViewItem(beisbolista.nombreBeisbolista);
            fila.SubItems.Add(beisbolista.posicion);
            fila.SubItems.Add(beisbolista.numeroJersey.ToString());
            //Nos marca error por la salida de datos, el metodo regresa un doble
            //y la salida es de tipo cadena entoces debemos convertir con el metodo .ToString();
            fila.SubItems.Add(beisbolista.PorcentajeBateo().ToString());
            //si ejecuto en este momento no me mostrara nada en el listview, necesito pasarselo
            //esto que acabamos de hacer es para que se cree la fila con la informacion necesaria.
            //ahora vamos a pasarle la informacion al listview
            lsvDatos.Items.Add(fila);
            //vamos a probar....

            //Listo ya se visualiza el listview
            //Recuerden es un control que sirve para representar la informacion en forma 
            //de tabla es decir en reglones y columnas.


        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
