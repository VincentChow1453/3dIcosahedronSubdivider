This repo is a snapshot of a personal project that I'm working on. At the point at which this snapshot was made, this project essentially amounts to a hex-tile based globe generator.
I've removed most of the planning documents that aren't directly related to the globe generator, both from the repo itself and the commit history.

There are currently 4 folders holding different classes, GlobeGeneration, MeshDrawing, MeshDrawing, and TileGeneration.
The classes in GlobeGeneration are used first to generate the globe and it's hexagonal/pentagonal tiles. 
    IcosahedronGenerator is essentially hard coded to generate 20 sided polyhedron (an icosahedron) and stores it in a GeodesicPolyhedron object.

    Geodesic polyhedrons are polyhedrons made up of triangles, approximating the shape of a sphere. The GeodesicPolyhedron class stores every triangle and the vertices that make them up.
    
    GeodesicSubdivider recursively divides every triangle of a given GeodesicPolyhedron into 4 smaller triangles until it reaches the desired number of subdivisions. I put a limit on 6 subdivisions (Any more than that, and it takes a long time to process/computers stop being able to handle it). With each iteration, it also normalizes the coordinates of the vertices of each triangle to a given radius, so each triangle becomes its own face.
    
    TileConsolidator creates the actual Hexagonal/Pentagonal tiles and puts everything into a mesh. Every vertex becomes the centerpoint of the tile, and the triangles that contain the vertex become the corners of the tile. Every vertex is either part of 5 or 6 triangles, and so each vertex is either a hexagon or pentagon. The first 12 vertices created in IcosahedronGenerator will always become pentagons, and the rest are hexagons. Each tile is given 5/6 unique vertices/corners, which are located at the centerpoints of the original vertex's triangles. These vertices can be used to create 5/6 new triangles, which when combined turn into a pentagonal/hexagonal tile.

    Due to the way the normalization in GeodesicSubdivider works, the pentagons and the hexagons closer to the pentagons are smaller than the hexagons farther from the pentagons. As such, after using GeodesicSubdivider, we can use GeodesicRelaxer to reduce the variance in size between hexagons by iteratively applying Hooke's law to the vertices. For each iteration, it calculates the average distance of all vertices from its neighbors. Using this, the displacement in Hooke's law will be equal to the difference between this average, and the distance between a given vertex and a given neighbor. The constant K in Hooke's law is by default set to be 0.3, which has good results. The number of iterations scales with the number of subdivides.

The classes under the MeshDrawing folder apply the material to the globe's mesh.
    BorderDrawer is intended to decide along which edges a border should be drawn. It goes to every tile in the globe, and then goes to every triangle. Each triangle is on the border with another tile, and a helper function is called to decide if a border should be drawn here. If so, then BorderDrawer marks the triangle to have a border drawn in the mesh. Currently, the helper function is a stub which always returns true, so every tile has a border.

    MapModeDrawer divides the tiles into submeshes, and gives each submesh a different material, although at present I only have 2 materials, and so submeshes alternate between the same red and yellow materials. It similarily goes through every map tile and calls a helper function to decide which submesh it should be assigned to, and then assigns materials to each submesh. At present, the helper function can divide hexagons from pentagons, and it can divide tiles into bands based on latitude/longitude. 


TileGeneration is just a bunch of stubs that don't have much to do with the creating the globe itself, but are important to the rest of my planned project.