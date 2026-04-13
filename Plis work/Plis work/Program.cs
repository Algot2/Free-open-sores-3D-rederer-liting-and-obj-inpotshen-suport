using System;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using System.Numerics;
using System.Diagnostics;

public struct FysekulColor {
    public required float r, g, b;
    public static FysekulColor operator *(FysekulColor col, float mult) => 
    new FysekulColor { 
        r = col.r * mult,
        b = col.b * mult,
        g = col.g * mult 
    };
    public static FysekulColor operator *(FysekulColor col, FysekulColor col2) =>
    new FysekulColor
    {
       r = col.r * col2.r,
       b = col.b * col2.b,
       g = col.g * col2.g
    };
    public static FysekulColor operator +(FysekulColor col, FysekulColor col2) => 
    new FysekulColor
    {
            r = col.r + col2.r,
            b = col.b + col2.b,
            g = col.g + col2.g
    };
    public static FysekulColor operator -(FysekulColor col, FysekulColor col2) => 
    new FysekulColor
    {
        r = col.r - col2.r,
        b = col.b - col2.b,
        g = col.g - col2.g
    };
    public Color ToColor() {
        float R = (r < 0) ? 0 : (r > 1) ? 1 : r;
        float G = (g < 0) ? 0 : (g > 1) ? 1 : g;
        float B = (b < 0) ? 0 : (b > 1) ? 1 : b;

        return Color.FromRgb((byte)(R * 255), (byte)(G * 255), (byte)(B * 255));
    }
    public static FysekulColor FromColor(Color color) {
        Vector4 col = (Vector4)color;

        return new FysekulColor {
            r = col.X, 
            g = col.Y, 
            b = col.Z
        };
    }
    public FysekulColor Clamp() => new FysekulColor { 
        r = r > 1 ? 1 : r < 0 ? 0 : r,
        b = b > 1 ? 1 : b < 0 ? 0 : b,
        g = g > 1 ? 1 : g < 0 ? 0 : g
    };
         
    
}
public class MeshReder {
    public static Vector2 roteate(Vector2 vec) => new Vector2(vec.Y, -vec.X);
    public static Vector2 Vec3ToVec2(Vector3 vec) => new Vector2(vec.X, vec.Y);
    public static bool isClokwise(int[] Try) {

        Vector2 v0 = Vec3ToVec2(Tranform.VertexList[Try[0]]);
        Vector2 v1 = Vec3ToVec2(Tranform.VertexList[Try[1]]);
        Vector2 P = Vec3ToVec2(Tranform.VertexList[Try[2]]);

        bool L = Vector2.Dot(roteate(v0 - P), (v0 - v1)) >= 0;

        return L;
    }
    public static Vector3 getVertexWhats(int[] Try, Vector3 pont)
    {
        Vector2 v0 = Vec3ToVec2(Tranform.VertexList[Try[0]]);
        Vector2 v1 = Vec3ToVec2(Tranform.VertexList[Try[1]]);
        Vector2 v2 = Vec3ToVec2(Tranform.VertexList[Try[2]]);
        Vector2 P = Vec3ToVec2(pont);

        float L0 = Vector2.Dot(roteate(v0 - P), (v0 - v1));
        float L1 = Vector2.Dot(roteate(v1 - P), (v1 - v2));
        float L2 = Vector2.Dot(roteate(v2 - P), (v2 - v0));

        return new Vector3(L0, L1, L2);
    }
  
    public static void InportObj()
    {
        List<Vector3> vert = new();
        List<int[]> trys = new();
        List<Color> col = new();
        List<Vector3> vertNorm = new();

        Random random = new Random(); 
        string[] file = File.ReadAllLines("C:\\Users\\algot.mellblom\\Desktop\\Tores.obj");

        for (int i = 0; i < file.Length; i++)
        {
            if (file[i][1] == " "[0])
            {
                if (file[i][0] == "v"[0])
                {
                    string[] newVert = file[i].Split(" ");
                    vert.Add(new Vector3(
                        float.Parse(newVert[1]),
                        float.Parse(newVert[2]),
                        float.Parse(newVert[3]))*500);
                }

                if (file[i][0] == "f"[0])
                {
                    string[] newTry = file[i].Split(" ");

                    string[] Try1 = newTry[1].Split("/");
                    string[] Try2 = newTry[2].Split("/");
                    string[] Try3 = newTry[3].Split("/");

                    trys.Add(new int[] { int.Parse(Try1[0]) - 1, int.Parse(Try2[0]) - 1, int.Parse(Try3[0]) - 1 });
                    col.Add(Color.FromRgb((byte)random.Next(0, 255), (byte)random.Next(0, 255), (byte)random.Next(0, 255)));
                    //col.Add(Color.Gray);
                }
            }
        }

        Tranform.TriagulList = trys;
        Tranform.VetrOridenList = vert.ToArray();
        Tranform.TryCol = col.ToArray();
    }

    // Beräknar dlupet på en pukt som om den skule prodekteras på tragens repektive plan
    public static double CulculateDepf(int[] Try, Vector3 vertexWhats) {
        double depf = 0;
        Vector3[] verts = new Vector3[] {
            Tranform.VertexList[Try[0]],
            Tranform.VertexList[Try[1]],
            Tranform.VertexList[Try[2]]
        };
        depf = (vertexWhats[0]*verts[0].Z + vertexWhats[1]*verts[1].Z + vertexWhats[2]*verts[2].Z) / (vertexWhats[0] + vertexWhats[1] + vertexWhats[2]);
        return Camra.FareClipingPane - (depf);
    }

    public static Vector3 getNormol(int[] Try) {
        Vector3 normol = new();

        // vetrtex posisoner
        Vector3 v0 = Tranform.VertexList[Try[0]];
        Vector3 v1 = Tranform.VertexList[Try[1]];
        Vector3 v2 = Tranform.VertexList[Try[2]];

        // kant vectorer
        Vector3 k0 = (v0 - v1);
        Vector3 k1 = (v1 - v2);
        Vector3 k2 = (v2 - v0);

        // normol bräkning
        normol = Vector3.Cross(k0, k2);

        return Vector3.Normalize(normol);
    }
}
public class PontLits {

    public static Matrix InversProdeksenMatrix = new();
    // Lits
    public static Vector3[] litePos = new Vector3[]{
        new Vector3(-2, 2, 2)
    };
    public static Color[] liteColor = new Color[]{
        Color.FromRgb(255, 255, 255),
    };
    public static float[] liteStregf = new float[]{
        75
    };

    // materol Setingds
    public static float smofnes = 150f;

    // ambient setings
    public static FysekulColor ambienst = new FysekulColor 
    {r = 0.15f, b = 0.15f, g = 0.15f, };
    public static void setUpOnStart()
    {
        InversProdeksenMatrix.matrixElements = new float[4, 4];

        float[,] mat = new float[4, 4];
        float S = 1 / (MathF.Tan((Camra.fov / 2f) * (MathF.PI / 180f)));

        float a = Camra.FareClipingPane / (Camra.FareClipingPane - Camra.nerClipingPane);
        float b = (Camra.nerClipingPane * Camra.FareClipingPane) / (Camra.FareClipingPane - Camra.nerClipingPane);
        mat[0, 0] = 1 / S; mat[0, 1] = 0; mat[0, 2] = 0; mat[0, 3] = 0;
        mat[1, 0] = 0; mat[1, 1] = 1 / S; mat[1, 2] = 0; mat[1, 3] = 0;
        mat[2, 0] = 0; mat[2, 1] = 0; mat[2, 2] = 1 / (-a); mat[2, 3] = 1 / ((-a) * (-b));
        mat[3, 0] = 0; mat[3, 1] = 0; mat[3, 2] = 0; mat[3, 3] = 1 / (-b);
        InversProdeksenMatrix.matrixElements = mat;
    }
    public static Color getColor(Vector3 CamraSpasePos, Vector3 norm, Color albitaColor) {
        
        FysekulColor albito = FysekulColor.FromColor(albitaColor);
        Vector4 p = (new Vector4
        {
            X = CamraSpasePos.X * (-CamraSpasePos.Z),
            Y = CamraSpasePos.Y * (-CamraSpasePos.Z),
            Z = CamraSpasePos.Z * Director.scale,
            W = CamraSpasePos.Z
        }) * (1f / Director.scale) * InversProdeksenMatrix;

        Vector3 pos = new Vector3(p.X, p.Y, p.Z);

        FysekulColor defuseLite = new FysekulColor{ r = 0, b = 0, g = 0 };
        FysekulColor spekeluer = new FysekulColor { r = 0, b = 0, g = 0 };
        
        // Camra culculashens
        Vector3 C = pos - Camra.posishen;
        Vector3 V = Vector3.Normalize(-C);

        for (int i = 0; i < litePos.Length; i++) {
            Vector3 D = pos - litePos[i];
            float distensSkerd = 1f / MathF.Pow(D.Length(), 2);
            Vector3 Dnorm = Vector3.Normalize(-D);

            // defuse lite colculasen
            float lumenesns = Vector3.Dot(Dnorm, norm);
            lumenesns *= liteStregf[i] * distensSkerd;
            defuseLite += FysekulColor.FromColor(liteColor[i]) * lumenesns;

            // spekeluere
            Vector3 H = Vector3.Normalize(Dnorm + V);
            float spelelurLumenesens = MathF.Max(0, Vector3.Dot(norm, H));
            spelelurLumenesens = MathF.Pow(spelelurLumenesens, smofnes);
            spelelurLumenesens *= liteStregf[i] * distensSkerd;

            spekeluer += FysekulColor.FromColor(liteColor[i]) * spelelurLumenesens;
        }

        return (spekeluer.Clamp() + (defuseLite.Clamp() + ambienst.Clamp()) * albito.Clamp()).ToColor();
    }
}
public class Camra
{
    //Camra steings
    public static Vector3 posishen = new Vector3(0, 0, 0);
    public static Vector3 rotashen = new Vector3(0, 0, 0);
    public static float fov = 75;
    public static float nerClipingPane = 0;
    public static float FareClipingPane = 100;
}
public class Tranform {
    public static Color[] TryCol = new Color[] { };
    public static Vector3[] TryNorm = new Vector3[] { };

    public static Vector3[] VetrOridenList = new Vector3[] { };

    public static Vector3[] VertexList = new Vector3[] { };
    public static List<int[]> TriagulList = new List<int[]> { };
    public static Vector3[] VertNorms = new Vector3[] { };

    public static Matrix RotashenMat = new();
    public static Matrix ProdeksnenMat = new();

    //Trasfomason steings
    public static Vector3 scale = new Vector3(0.0035f, 0.0035f, 0.0035f);
    public static Vector3 posishen = new Vector3(0, 0, -7.5f); // y=2;
    public static Vector3 rotashen = new Vector3(-180, 0, 45);
    //bas vectorer
    public static Vector3 i = new Vector3(1, 0, 0);
    public static Vector3 j = new Vector3(0, 1, 0);
    public static Vector3 k = new Vector3(0, 0, 1); 

    public static void SetUpOnStart()
    {
        float[,] mat = new float[3, 3];
        Vector3 r = rotashen * (MathF.PI/180f);
        mat[0, 0] = MathF.Cos(r.X) * MathF.Cos(r.Y); mat[1, 0] = MathF.Cos(r.X) * MathF.Sin(r.Y) * MathF.Sin(r.Z) - MathF.Sin(r.X) * MathF.Cos(r.Z); mat[2, 0] = MathF.Cos(r.X) * MathF.Sin(r.Y) * MathF.Cos(r.Z) + MathF.Sin(r.X) * MathF.Sin(r.Z);
        mat[0, 1] = MathF.Sin(r.X) * MathF.Cos(r.Y); mat[1, 1] = MathF.Sin(r.X) * MathF.Sin(r.Y) * MathF.Sin(r.Z) + MathF.Cos(r.X) * MathF.Cos(r.Z); mat[2, 1] = MathF.Sin(r.X) * MathF.Sin(r.Y) * MathF.Cos(r.Z) - MathF.Cos(r.X) * MathF.Sin(r.Z);
        mat[0, 2] = -MathF.Sin(r.Y);                 mat[1, 2] = MathF.Sin(r.X) * MathF.Sin(r.Y);                                                    mat[2, 2] = MathF.Cos(r.Y) * MathF.Cos(r.Z);
        RotashenMat.matrixElements = mat;

        mat = new float[4, 4];
        float S = 1 / (MathF.Tan((Camra.fov/2f) * (MathF.PI / 180f)));

        float a = Camra.FareClipingPane / (Camra.FareClipingPane - Camra.nerClipingPane);
        float b = (Camra.nerClipingPane * Camra.FareClipingPane) / (Camra.FareClipingPane - Camra.nerClipingPane);
        mat[0, 0] = S; mat[0, 1] = 0; mat[0, 2] = 0;  mat[0, 3] = 0;
        mat[1, 0] = 0; mat[1, 1] = S; mat[1, 2] = 0;  mat[1, 3] = 0;
        mat[2, 0] = 0; mat[2, 1] = 0; mat[2, 2] = -a;  mat[2, 3] = -1;
        mat[3, 0] = 0; mat[3, 1] = 0; mat[3, 2] = -b;  mat[3, 3] = 0;
        ProdeksnenMat.matrixElements = mat;

        i = new Vector3(1, 0, 0);
        j = new Vector3(0, 1, 0);
        k = new Vector3(0, 0, 1);

        VertexList = VetrOridenList.ToArray();
    }
    public static void ScaleTranfomashen()
    {
        i *= scale.X;
        j *= scale.Y;
        k *= scale.Z;
    } 
    public static void RotashelolTranfomashen()
    {
        i *= RotashenMat;
        j *= RotashenMat;
        k *= RotashenMat;
    }
    public static void PredeksenTranfomashen() {

        if (Director.dontProdjectOBJ) return;

        for (int n = 0; n < VertexList.Length; n++) {
            Vector4 pos = new Vector4 
            { 
                X = VertexList[n].X / -VertexList[n].Z,
                Y = VertexList[n].Y / -VertexList[n].Z,
                Z = VertexList[n].Z,
                W = -VertexList[n].Z
            };

            pos *= ProdeksnenMat;
            VertexList[n] = new Vector3(pos.X, pos.Y, pos.W);

        }
    }
    public static void PreformTranfomashens() {
        
        RotashelolTranfomashen();
        ScaleTranfomashen();
        for (int n = 0; n < VertexList.Length; n++)
        {
            VertexList[n] =
                  VertexList[n].X * i
                + VertexList[n].Y * j
                + VertexList[n].Z * k;
          
            VertexList[n] += posishen;
            VertexList[n] += Vector3.UnitY * (float)Math.Sin(VertexList[n].X * 2 + rotashen.Y * (2*Math.PI)/30)*0.5f;
        }

        ComputeNormols();
        //for (int i = 0; i < PontLits.litePos.Length; i++) {
        //    PontLits.litePos[i] = VertexList[i] + VertNorms[i] * 0.1f;
        //    Console.WriteLine(PontLits.litePos[i]);
        //}

        PredeksenTranfomashen();

        for (int n = 0; n < VertexList.Length; n++)
        {

            VertexList[n] =
                new Vector3(VertexList[n].X * Director.scale, VertexList[n].Y * Director.scale, VertexList[n].Z)
                + new Vector3(1, 1, 0) * Director.scale / 2f;
        }

    }

    // finds all tryaaguls that inclods the spesefid vertexs
    public static List<int> TryConekted(int vert) {
        List<int> ConentedTrys = new List<int>();
        for (int i = 0; i < TriagulList.Count; i++) {
            if (TriagulList[i][0] == vert) ConentedTrys.Add(i);
            if (TriagulList[i][1] == vert) ConentedTrys.Add(i);
            if (TriagulList[i][2] == vert) ConentedTrys.Add(i);
        }

        return ConentedTrys;
    }
    public static void ComputeNormols() {

        List<Vector3> Norm = new List<Vector3>() { };
        List<Vector3> VertNorm = new List<Vector3>() { };

        // try normols
        for (int i = 0; i < TriagulList.Count; i++) {
            Norm.Add(MeshReder.getNormol(TriagulList[i]));
        }
        TryNorm = Norm.ToArray();

        // vertex normols
        if (Director.SmofeShadeing) {
            
            for (int i = 0; i < VertexList.Length; i++)
                VertNorm.Add(Vector3.Zero);

            for (int i = 0; i < TriagulList.Count; i++)
                for (int j = 0; j < 3; j++)
                    VertNorm[TriagulList[i][j]] += TryNorm[i];

            // Fixing stishing/disconekted vertyses normols
            for (int i = 0; i < VertexList.Length; i++)
                for (int j = 0; j < VertexList.Length; j++)
                    if (VertexList[i] == VertexList[j]) {
                        VertNorm[i] += VertNorm[j];
                        VertNorm[j] += VertNorm[i];
                    }


            for (int i = 0; i < VertexList.Length; i++)
                VertNorm[i] = Vector3.Normalize(VertNorm[i]);

            VertNorms = VertNorm.ToArray();
        }
    }
}
public struct Matrix {
    public float[,] matrixElements;
    public static Vector4 operator *(Vector4 A, Matrix B){

        Vector4 ret = new Vector4 { 
        
            X = 
            A.X * B.matrixElements[0, 0] + 
            A.Y * B.matrixElements[1, 0] + 
            A.Z * B.matrixElements[2, 0] + 
            A.W * B.matrixElements[3, 0],

            Y = 
            A.X * B.matrixElements[0, 1] +
            A.Y * B.matrixElements[1, 1] +
            A.Z * B.matrixElements[2, 1] +
            A.W * B.matrixElements[3, 1],

            Z =
            A.X * B.matrixElements[0, 2] +
            A.Y * B.matrixElements[1, 2] +
            A.Z * B.matrixElements[2, 2] +
            A.W * B.matrixElements[3, 2],

            W = 
            A.X * B.matrixElements[0, 3] +
            A.Y * B.matrixElements[1, 3] +
            A.Z * B.matrixElements[2, 3] +
            A.W * B.matrixElements[3, 3]

        };

        return ret;
    }
    public static Vector3 operator *(Vector3 A, Matrix B)
    {

        Vector3 ret = new Vector3
        {
            X = 
            A.X * B.matrixElements[0, 0] +
            A.Y * B.matrixElements[1, 0] +
            A.Z * B.matrixElements[2, 0],

            Y = 
            A.X * B.matrixElements[0, 1] +
            A.Y * B.matrixElements[1, 1] +
            A.Z * B.matrixElements[2, 1],

            Z = 
            A.X * B.matrixElements[0, 2] +
            A.Y * B.matrixElements[1, 2] +
            A.Z * B.matrixElements[2, 2],
        };

        return ret;
    }

}
public class Director {

    //SpesholRederSetings

    public static bool rederOnlyVerts = false;
    public static bool dontProdjectOBJ = false;
    public static bool dontRederLigt = false;
    public static bool ignorDepf = false;

    public static int scale = 2500;
    public static Color[,] ColorBuffer = new Color[2500, 2500];
    public static double[,] DjupeBuffer = new double[2500, 2500];
    public static Vector3[,] NormolBufffer = new Vector3[2500, 2500];
    public static Vector3[,] WorldPosnts = new Vector3[2500, 2500];
    public static bool SmofeShadeing = true;

    public static void DrawCir(int r, Vector3 pos, Color col) {
        int x = scale-(int)pos.X;
        int y = scale-(int)pos.Y;

        for (int i = -r; i < r; i++)
            for (int j = -r; j < r; j++) {

                int posX = i + x;
                int posY = j + y;
                if (new Vector2(i, j).Length() <= r 
                    && (posX > 0 && posX < scale)
                    && (posY > 0 && posY < scale))
                    ColorBuffer[i+x, j+y] = col;
            }
    } 
    public static void RederImish()
    {
        for (int i = 0; i < Tranform.TriagulList.Count; i++)
        {
            int[] Tri = Tranform.TriagulList[i];

            if (rederOnlyVerts) { 
                DrawCir(5, Tranform.VertexList[Tri[0]], Color.Red);
                DrawCir(5, Tranform.VertexList[Tri[1]], Color.Red);
                DrawCir(5, Tranform.VertexList[Tri[2]], Color.Red); 
            }
            if (!rederOnlyVerts && MeshReder.isClokwise(Tri))
            {
                // box culing
                Vector3 vec3 = new();
                Vector4 Box = new Vector4(scale, scale, 0, 0);
                for (int j = 0; j < Tri.Length; j++)
                {
                    vec3 = Tranform.VertexList[Tri[j]];

                    if (Box.X > vec3.X)
                        Box.X = MathF.Max(1, vec3.X);

                    if (Box.Y > vec3.Y)
                        Box.Y = MathF.Max(1, vec3.Y);

                    if (Box.Z < vec3.X)
                        Box.Z = MathF.Min(scale - 1, vec3.X);

                    if (Box.W < vec3.Y)
                        Box.W = MathF.Min(scale - 1, vec3.Y);
                }


                // redering
                for (int x = (int)Box.X; x <= (int)Box.Z; x++)
                    for (int y = (int)Box.Y; y <= (int)Box.W; y++)
                    {
                        Vector3 W = MeshReder.getVertexWhats(Tri, new Vector3(x, y, 0));
                        if (W.X >= 0 && W.Y >= 0 && W.Z >= 0)
                        {

                            double depf = MeshReder.CulculateDepf(Tri, W);
                            if (depf > DjupeBuffer[x, y] || ignorDepf)
                            {
                                // depf map
                                DjupeBuffer[x, y] = depf;

                                // normol map
                                {
                                    int[] Try = Tranform.TriagulList[i];

                                    Vector2 v0 = MeshReder.Vec3ToVec2(Tranform.VertexList[Try[0]]);
                                    Vector2 v1 = MeshReder.Vec3ToVec2(Tranform.VertexList[Try[1]]);
                                    Vector2 v2 = MeshReder.Vec3ToVec2(Tranform.VertexList[Try[2]]);

                                    Vector2 v0v1 = v1 - v0;
                                    Vector2 v0v2 = v2 - v0;
                                    Vector2 v0p = new Vector2(x, y) - v0;

                                    float d00 = Vector2.Dot(v0v1, v0v1);
                                    float d01 = Vector2.Dot(v0v1, v0v2);
                                    float d11 = Vector2.Dot(v0v2, v0v2);
                                    float d20 = Vector2.Dot(v0p, v0v1);
                                    float d21 = Vector2.Dot(v0p, v0v2);
                                    float denom = d00 * d11 - d01 * d01;

                                    float w1 = (d11 * d20 - d01 * d21) / denom;
                                    float w2 = (d00 * d21 - d01 * d20) / denom;
                                    float w0 = 1 - w1 - w2;

                                    NormolBufffer[x, y] = Vector3.Normalize(
                                                                Tranform.VertNorms[Try[0]] * w0 +
                                                                Tranform.VertNorms[Try[1]] * w1 +
                                                                Tranform.VertNorms[Try[2]] * w2);

                                }

                                // albita map
                                ColorBuffer[x, y] = Tranform.TryCol[i];
                            }
                        }

                        {
                            // Redering normol buffer
                            //float molt = 255;
                            //ColorBuffer[x, y] = Color.FromRgb(
                            //    (byte)((0.5f + 0.5f * NormolBufffer[x, y].X) * molt),
                            //    (byte)((0.5f + 0.5f * NormolBufffer[x, y].Y) * molt),
                            //    (byte)((0.5f + 0.5f * NormolBufffer[x, y].Z) * molt));

                            //Draw depf bufer
                            //float scaleer = 15;
                            //ColorBuffer[x, y] = Color.FromRgb((byte)(DjupeBuffer[x, y] * scaleer), (byte)(DjupeBuffer[x, y] * scaleer), (byte)(DjupeBuffer[x, y] * scaleer));
                        }
                        //Boding-box debug code
                        //if (x == (int)Box.X || x == (int)Box.Z || y == (int)Box.Y || y == (int)Box.W)
                        //    ColorBuffer[x, y] = Color.White;
                    }
            }
        }
        Console.WriteLine(@"
redering coplit");

        // Fragment shading
        if (!dontRederLigt)
            for (int x = 0; x < scale; x++)
                for (int y = 0; y < scale; y++)
                {
                    if (DjupeBuffer[x, y] != 0)
                    {

                        if (WorldPosnts[x, y] == Vector3.Zero)
                            WorldPosnts[x, y] = ScenToWorld(x, y);

                        ColorBuffer[x, y] = PontLits.getColor(WorldPosnts[x, y], NormolBufffer[x, y], ColorBuffer[x, y]);
                    }
                }
        //FysekulColor.FromColor(ColorBuffer[x, y])
        //new FysekulColor { r = 1, b = 1, g = 1 }

    }
    public static Vector3 ScenToWorld(int x, int y) => 
        new Vector3(x, y, (float)DjupeBuffer[x, y] - Camra.FareClipingPane);

    public static void Main()
    {
        int iterasens = 0;
        Tranform.SetUpOnStart();
        PontLits.setUpOnStart();
        MeshReder.InportObj();
        int targetInstenses = 30
        while (true)
        {
            if (targetInstenses <= 0) Console.ReadLine();
            Tranform.SetUpOnStart();
            PontLits.setUpOnStart();
            ColorBuffer = new Color[2500, 2500];
            DjupeBuffer = new double[2500, 2500];
            NormolBufffer = new Vector3[2500, 2500];
            WorldPosnts = new Vector3[2500, 2500];
            Console.WriteLine(@"
Reder?");
            Tranform.PreformTranfomashens();
            Console.WriteLine(@"
Suksefule preformd the nesesey tranfomashens");
            RederImish();
            ImageHelper.SaveInitsh(ColorBuffer, iterasens);
            Console.WriteLine(@"
Imish has reders coplitly");
            if (targetInstenses <= 0)
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = "C:\\Users\\algot.mellblom\\Desktop\\image" + iterasens + ".png",
                    UseShellExecute = true
                });
            }
            iterasens++;
            targetInstenses--;
            Tranform.rotashen.Y = iterasens;
        }
    }
}
public static class ImageHelper
    {
        public static Image<Rgba32> ColorArrayToImage(Color[,] pixels, int width, int height)
        {
            var image = new Image<Rgba32>(width, height);
            for (int y = 0; y < height; y++)
                for (int x = 0; x < width; x++)
                    image[x, y] = pixels[x, y];

            return image;
        }

        public static void SaveInitsh(Color[,] pixels, int i)
        {
            var image = ColorArrayToImage(pixels, pixels.GetLength(0), pixels.GetLength(1));
            image.SaveAsPng("C:\\Users\\algot.mellblom\\Desktop\\image"+ i +".png");
        }
    }
