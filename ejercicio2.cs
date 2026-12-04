

//ejercicio 2 - copiar en la clase archivo


     //ejercicio 2

        public void IntercambiarImpares(string NArch1)
        {
            int i, j, x, y, p;

            Abrir_Modificar(NArch1);

         
            i = 1;
            j = Tamaño();

            while (i < j)
            {
                x = LeerR(i);

                while (i < j && x % 2 == 0)
                {
                    i++;
                    x = LeerR(i);
                }

                y = LeerR(j);

                while (i < j && y % 2 == 0)
                {
                    j--;
                    y = LeerR(j);
                }

                if (i < j)
                {
                    GrabarR(i, y);
                    GrabarR(j, x);

                    i++;
                    j--;
                }
            }

     
            for (i = 1; i < Tamaño(); i++)
            {
                x = LeerR(i);

                if (x % 2 == 0)
                {
                    p = i;

                    for (j = i + 1; j <= Tamaño(); j++)
                    {
                        y = LeerR(j);

                        if (y % 2 == 0 && y < x)
                        {
                            x = y;
                            p = j;
                        }
                    }

                    if (p != i)
                    {
                        y = LeerR(i);

                        GrabarR(i, x);
                        GrabarR(p, y);
                    }
                }
            }

            Cerrar_Modificar();
        }

        public void Abrir_Modificar(string NArch1)
        {
            NArch = NArch1;
            Stream = new FileStream(NArch, FileMode.Open, FileAccess.ReadWrite);
            Reader1 = new BinaryReader(Stream, Encoding.UTF8, true);
            Writer1 = new BinaryWriter(Stream, Encoding.UTF8, true);
        }

        public void Cerrar_Modificar()
        {
            Writer1.Flush();
            Reader1.Close();
            Writer1.Close();
            Stream.Close();
        }



// llamada del ejercicio2 - copiar en la clase form1.cs
           openFileDialog1.ShowDialog();
            string n1 = openFileDialog1.FileName;

            A1.IntercambiarImpares(n1);






