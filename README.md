# DungeonHackPlayTime
A space for me to play around with Directx and 3d programming in general.
WARNING!! Here you will definitely not find clean code, pretty patterns or other nice things :)

This is repo is entirely meant for me to play around with DirectX and other graphics stuff that I find interesting.

So this means that there are a ton of known issues that I will get to eventually, these include but are not limited to the following:
1) Shitty map editor. Yes, I know WPF (wtf more like it) - I've completely screwed up the implementation and idea behind WPF and MVVM. I started out wanting to test and play around with WPF - now I'm invested :( would probably have been better to stick with Windows Forms...
2) Need to sort out the sector / lineseg crap...
3) Switch to Deferred rendering and command lists - will ease transition to Directx12 and better be able to use multi threaded rendering.
That said the following features have been implemented:

1) Maps/Mazes are generated randomly by using a growing tree algorithm (http://weblog.jamisbuck.org/2011/1/27/maze-generation-growing-tree-algorithm#)
2) Normal, Bump and Specular mapping have been implemented.
3) Directional, Point and Spot lights are supported.
4) World Space partitioning is done via QuadTree partitioning (to be upgraded to Octtree at later date)
5) Quad tree is rendered in parallel using deferred rendering.
6) Occlussion culling (CPU side) is done via a software based rasterizer and depth buffer. Done only for occluder meshes (walls, floors, ceilings).
7) Fustrum culling.

Todo:
1) Switch to deferred shading for better lighting/post processing possibilities.
2) Switch to DirectX12
