using System;
using System.CodeDom.Compiler;
using JetBrains.Annotations;
using Unity.Mathematics;
using UnityEngine;

class IcosahedronGenerator : MonoBehaviour
{
    public static GeodesicPolyhedron Generate(float radius)
    {
        GeodesicPolyhedron icosahedron=new GeodesicPolyhedron(radius);
        Vector3 tempVertice;

        //topmost vertice
        tempVertice=new Vector3(0, radius, 0);
        icosahedron.vertices.Add(tempVertice);

        //Upper middle row of 5 vertices
        float phi=60;//phi=angle from the y-axis(elevation angle)
        tempVertice.y=radius*math.cos(math.radians(phi));//technically we also multiply by sin(90), but that's equal to 1 so we don't need to
        for(int theta = 0; theta < 360; theta+=72)//theta=angle around the y-axis
        {
            tempVertice.x=radius*math.cos(math.radians(theta))*math.sin(math.radians(phi));
            tempVertice.z=radius*math.sin(math.radians(theta))*math.sin(math.radians(phi));
            //Debug.Log("Upper: "+theta+" "+tempVertice);
            icosahedron.vertices.Add(tempVertice);
        }

        //Lower middle row of vertices
        phi=60;//phi=angle from the y-axis(elevation angle)
        tempVertice.y=-1*radius*math.cos(math.radians(phi));
        for(int theta = 36; theta < 396; theta+=72)//theta=angle along the y-axis
        {
            tempVertice.x=radius*math.cos(math.radians(theta))*math.sin(math.radians(phi));
            tempVertice.z=radius*math.sin(math.radians(theta))*math.sin(math.radians(phi));
            //Debug.Log("Lower #"+icosahedron.vertices.Count+": "+theta+" "+tempVertice);
            icosahedron.vertices.Add(tempVertice);
        }

        //Bottom most vertice
        tempVertice=new Vector3(0, radius*-1, 0);
        icosahedron.vertices.Add(tempVertice);

        //Top faces
        for(int i = 0; i < 4; i++)
        {
            icosahedron.triangles.Add(0);
            icosahedron.triangles.Add(1+i);
            icosahedron.triangles.Add(2+i);
        }
        icosahedron.triangles.Add(0);
        icosahedron.triangles.Add(5);
        icosahedron.triangles.Add(1);

        //Middle Faces
        icosahedron.triangles.Add(1);
        icosahedron.triangles.Add(1+5);
        icosahedron.triangles.Add(1+1);
        icosahedron.triangles.Add(1);
        icosahedron.triangles.Add(1+4+5);
        icosahedron.triangles.Add(1+5);
        for(int i=2; i <=4; i++)
        {
            icosahedron.triangles.Add(i);
            icosahedron.triangles.Add(i+5);
            icosahedron.triangles.Add(i+1);
            icosahedron.triangles.Add(i);
            icosahedron.triangles.Add(i+4);
            icosahedron.triangles.Add(i+5);
        }
        icosahedron.triangles.Add(5);
        icosahedron.triangles.Add(5+5);
        icosahedron.triangles.Add(1);
        icosahedron.triangles.Add(5);
        icosahedron.triangles.Add(5+4);
        icosahedron.triangles.Add(5+5);

        //Lower faces
        for(int i = 0; i < 4; i++)
        {
            icosahedron.triangles.Add(11);
            icosahedron.triangles.Add(11-i-1);
            icosahedron.triangles.Add(11-i-2);
        }
        icosahedron.triangles.Add(11);
        icosahedron.triangles.Add(6);
        icosahedron.triangles.Add(10);



        return icosahedron;
    }
}
