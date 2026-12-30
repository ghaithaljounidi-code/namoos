from look import *
D = read('../../Assets/Resources/Models/tent.bytes'); fresh(); p = [('17130f', .95, 0), ('221c17', .95, 0), ('8e1c17', .9, 0), ('e6dcc4', .9, 0), ('c9681f', .9, 0), ('5a3a20', .8, 0), ('a08a5c', .9, 0), ('c9962f', .25, 1), ('999999', .3, 1), ('6d6257', .9, 0), ('48602c', .9, 0), ('ff5a10', .9, 0)]
place(D['tent'], 'tent', p); place(D['fire'], 'fire', p, (0, 0, 8.5)); s = stage(1600, 800, (5.5, 1.9, 15), (0, 1.4, 1), 34, (50, 0, 160)); s.render.filepath = sys.argv[1]; bpy.ops.render.render(write_still=True)
