
//ejercicio 1 - copiar en la clase archivo - repechaje sg


      //ejercicio 1

        public void MayorFrecuencia(string NArch1, ref int ele, ref int frec)
        {
            int anterior, actual;
            int mayFrec = 0;

            ele = 0;
            frec = 0;

            Abrir_Leer(NArch1);

            if (!VerifiFin())
            {
                anterior = Leer();
                frec = 1;
                mayFrec = 1;
                ele = anterior;

                while (!VerifiFin())
                {
                    actual = Leer();

                    if (actual == anterior)
                    {
                        frec++;
                    }
                    else
                    {
                        if (frec > mayFrec)
                        {
                            mayFrec = frec;
                            ele = anterior;
                        }

                        anterior = actual;
                        frec = 1;
                    }
                }

                if (frec > mayFrec)
                {
                    mayFrec = frec;
                    ele = anterior;
                }

                frec = mayFrec;
            }

            Cerrar_Leer();
        }
  






// llamada del ejercicio1 - copiar en la clase form1.cs
            openFileDialog1.ShowDialog();

            int ele = 0;
            int frec = 0;

            A1.MayorFrecuencia(openFileDialog1.FileName,
                               ref ele, ref frec);

            textBox2.Text = "Ele = " + ele;
            textBox3.Text = "Frec = " + frec;








 
