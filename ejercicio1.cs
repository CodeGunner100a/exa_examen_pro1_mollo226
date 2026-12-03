
//ejercicio 1 - copiar en la clase archivo


   public void UnionPares(string NArch1, ref ArchSec A2,
                               string NArch2, ref ArchSec A3,
                               string NArch3)
        {
            int d1 = 0, d2 = 0;
            bool b1 = false, b2 = false;
            bool b = true;

            Abrir_Leer(NArch1);
            A2.Abrir_Leer(NArch2);
            A3.Abrir_Grabar(NArch3);

            while (b)
            {
                if (!b1)
                {
                    while (!VerifiFin() && !b1)
                    {
                        d1 = Leer();

                        if (d1 % 2 == 0)
                            b1 = true;
                    }
                }

                if (!b2)
                {
                    while (!A2.VerifiFin() && !b2)
                    {
                        d2 = A2.Leer();

                        if (d2 % 2 == 0)
                            b2 = true;
                    }
                }

                if (b1 && b2)
                {
                    if (d1 < d2)
                    {
                        A3.Grabar(d1);
                        b1 = false;
                    }
                    else
                    {
                        A3.Grabar(d2);
                        b2 = false;
                    }
                }
                else
                {
                    if (b1)
                    {
                        A3.Grabar(d1);
                        b1 = false;
                    }
                    else
                    {
                        if (b2)
                        {
                            A3.Grabar(d2);
                            b2 = false;
                        }
                        else
                            b = false;
                    }
                }
            }

            Cerrar_Leer();
            A2.Cerrar_Leer();
            A3.Cerrar_Grabar();
        }

  






// llamada del ejercicio1 - copiar en la clase form1.cs
  openFileDialog1.ShowDialog();
            string n1 = openFileDialog1.FileName;

            openFileDialog2.ShowDialog();
            string n2 = openFileDialog2.FileName;

            saveFileDialog1.ShowDialog();
            string n3 = saveFileDialog1.FileName;

            A1.UnionPares(n1, ref A2, n2, ref A3, n3);








 
