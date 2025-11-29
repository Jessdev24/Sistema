using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace SISTEMA_PYMES_03
{
    public partial class frmTractores : Form
    {
        public frmTractores()
        {
            InitializeComponent();
        }

        ClsTractores a = new ClsTractores();

        void validarNumeros(KeyPressEventArgs e)
        {
            CultureInfo cc = System.Threading.Thread.CurrentThread.CurrentCulture;
            if (e.KeyChar == 8 || char.IsNumber(e.KeyChar)) // sin punto decimal-> || e.KeyChar.ToString() == cc.NumberFormat.NumberDecimalSeparator)
            { e.Handled = false; }
            else e.Handled = true;
        }
        private void btnsalir_Click(object sender, EventArgs e)
        {
            this.Close();
            
        }

        public void EstadoInicial()
        {
           
        }

        public void ActualizaDgArticulos()
        {
        }
       
        private void frmArticulos_Load_2(object sender, EventArgs e)
        {
           
        }
        public void habilita()
        {
            
        }



        private void txtcodigo_KeyPress(object sender, KeyPressEventArgs e)
        {
            
        }
        
        private void txtdescripcion_KeyPress(object sender, KeyPressEventArgs e)
        {

        }
        private void txtpcompra_KeyPress(object sender, KeyPressEventArgs e)
        {
        }
    
        private void txtpventa_KeyPress(object sender, KeyPressEventArgs e)
        {
        }
        private void txtexistencia_KeyPress(object sender, KeyPressEventArgs e)
        {
        }
        private void txtminimo_KeyPress(object sender, KeyPressEventArgs e)
        {
        }
        private void txtmaximo_KeyPress(object sender, KeyPressEventArgs e)
        {
        }
        
       private void txtcodigopproveedor_KeyPress(object sender, KeyPressEventArgs e)
        {
           
        }
   
        private void dgarticulos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }


        public void limpiar()
        {
            
        
        }

        public void deshabilitar()
        {
           
           
        }

        /*private void btnguardar_Click(object sender, EventArgs e)
        {
            float pcompra, pventa, existencia, minimo, maximo;
            int codProveedor;

             Intentamos convertir los campos numéricos, y si alguno falla, mostramos el mensaje de error
            if (!float.TryParse(txtpcompra.Text, out pcompra) ||
                !float.TryParse(txtpventa.Text, out pventa) ||
                !float.TryParse(txtexistencia.Text, out existencia) ||
                !float.TryParse(txtminimo.Text, out minimo) ||
                !float.TryParse(txtmaximo.Text, out maximo) ||
                !int.TryParse(txtcodigoproveedor.Text, out codProveedor))
            {
                MessageBox.Show("Tipo de dato no válido");
                return; // No continúa con el guardado
            }

            // Si todo es válido, asignamos los valores
            a.codigo = txtcodigo.Text;
            a.descripcion = txtdescripcion.Text;
            a.pcompra = pcompra;
            a.pventa = pventa;
            a.existencia = existencia;
            a.mínimo = minimo;
            a.máximo = maximo;
            a.códigoproveedor = codProveedor;

            if (a.Guardar())
            {
                dgarticulos.DataSource = a.Listado();
                MessageBox.Show("Guardado con éxito");
                btnguardar.Enabled = false;
                limpiar();
                deshabilitar();
                txtcodigo.Enabled = true;
                txtcodigo.Focus();
            }
        }*/



        /*private void btnmodificar_Click(object sender, EventArgs e)
        {
            a.codigo = txtcodigo.Text;
            a.descripcion = txtdescripcion.Text;
            a.pcompra = float.Parse(txtpcompra.Text);
            a.pventa = float.Parse(txtpventa.Text);
            a.existencia = float.Parse(txtexistencia.Text);
            a.mínimo = float.Parse(txtminimo.Text);
            a.máximo = float.Parse(txtmaximo.Text);
            a.códigoproveedor = int.Parse(txtcodigoproveedor.Text);
            if (a.Modificar())
            {
                dgarticulos.DataSource = a.Listado();
                MessageBox.Show("Modificado con exito");
                btnmodificar.Enabled = false;
                btneliminar.Enabled = false;
                limpiar();
                deshabilitar();
                txtcodigo.Enabled = true;
                txtcodigo.Focus();
            }
        }*/


        /*private void btneliminar_Click(object sender, EventArgs e)
         {
             a.codigo = txtcodigo.Text;
             int codigoInt;
             if (int.TryParse(a.codigo, out codigoInt))
             {
                 if (a.Eliminar(codigoInt))
                 {
                     dgarticulos.DataSource = a.Listado();
                     MessageBox.Show("Eliminado con éxito");
                     btnmodificar.Enabled = false;
                     btneliminar.Enabled = false;
                     limpiar();
                     deshabilitar();
                     txtcodigo.Enabled = true;
                     txtcodigo.Focus();
                 }


             }

             else
             {
                 MessageBox.Show("El código ingresado no es un número válido.");
             }
         }*/

        private void dgarticulos_CellClick(object sender, DataGridViewCellEventArgs e)
       {
           

       }

        private void button6_Click(object sender, EventArgs e)
        {
            
        }

        private void button3_Click(object sender, EventArgs e)
        {
           
        }
    }
}

