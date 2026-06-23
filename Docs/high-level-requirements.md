## Requirements:

Implement a REST API for a single user Google-sheet-like program in object oriented language (C\#,Java,Python etc .. ).  
The REST API includes two functions: Get and Set for a cell.   
There are three supported types for cell:   
value (number);   
ref (to other cell);   
formula (only plus operation):

1. number \- 2, 5.7, 400  
2. ref \- B3, F9  
3. formula \- A3+B6+88  
   Example:  
   ![][image1]  

example:

|   | A              | B                  | C                            |
|---|----------------|--------------------|------------------------------|
| 1 | 5              | A1                 | A1 + B1                      |
| 2 | C1 + B1 + A1   | C1 + B1 + A1 + 3   | C1 + B1 + A1 + A2 + B2       |
| 3 |                |                    |                              |

A1 - 5

B1 - A1 -> 5

C1 - A1 + B1 -> 10
   

The get api should only return the cell computed value as a number.  
The expected result must be a working, production-ready REST API designed for a web application integration.  
Bonus: Add an extra api that returns the full sheet state.

Implementation must include a persistent database layer for cell data storage, no need to address authorization, sheet ownership, etc

Execute the implementation using an agentic workflow, leveraging the LLM for concurrent implementation. Try to make the agent complete as much as possible of the work unprompted.

**Only for Phase 2**  
Design and implement a [Claude skill](https://claude.com/skills) to allow for the seamless addition of new formula types beyond the initial plus operation.

This code will be subjected to production-grade code review, validation and stress testing where  relevant.

**Important \- make sure to save the plan as a file , and the complete code.**

## Discussion points:

1. Execution Plan  
2. Object oriented decisions.  
3. Design patterns and application components.    
4. Data Modeling.  
5. Edge case planning and tests.

## Deliverables:

Send all task artifacts including the **plan**, the code , and chat transcript (in cli you can use `/export my-session-notes.md`).

[image1]: <data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAAnAAAAELCAYAAABZHrs8AAAaYElEQVR4Xu3c/b9VU+IH8O+fRSI9l5Q8VCQpKdMUUZoSJXqSb6hBMx4zZYRrohHqqxlRYSR6FokeVTdNt0ff39bX2vM9xzl7d2+3Tpe7um+v1/t1915r7XVPtffan73WPv4r/P9/X3/9Tfjpp/8FAKCV+y8BDgAgLQIcAEBiBDgAgMQIcAAAiRHgAAASI8ABACQm2QC3detX4ZJ2ncLBg/WFOgCAi5kABwCQmJoD3K5de8LiV98I+/btz/ZPnjwVtm37uly/9O/vVm3/ZeErYfvXO8plcXv16o/D8y/8JZw+/VPYv/9AeONvS0N9/Y/lNsveWZ71H3/Pd9/vysryAe7w4SNZu02bt5aPe2vpsnDixMmqzwsAkLqaAlyXbr3Da68vybbH3P2HMHnK9Gz7hn6Dwkt/+Wt49L/nhlOnTmdl//P+P8vHvffe++Vg9fC02eXyGMj++cFH2XafvgPC35Yszbbbte9SDm63DB4eFrz0clWAu3vsxHDfpKlZfazrc82AbDsGwsrPCwBwMagpwF16WefwyuK68OZbb4f7Jz8cbhw4NCv/bN360KlLr9ChY8+q9hs3bgmLXn41zH70iXDgwMGsLAauUn0MZHEGL26PHXdfeHTOvGz78g7dy23m/+m5MHLUPVUBrlOXq7M+4+d45tkFllYBgItaTQEuzoxNvO/BsukzHs3KGxqOh6v79As33fyfQBd9uWFTGD9hcrZU+vT858IPP5wlwN076YwBLs7Kxb4rA1z8+fvRY6s+y969/1nSBQC42NQU4OJy5p1jxv987I7w11deDwsXLc7K21/RLWzevC18/PG/yu+7xZmzGKriO3NxybO0JNqcABfLY3CLy7E9rro2LFu2vCrAxXbXXj8w+31r134apkydkS2fvrf8/XJ/AAAXi5oCXAxhd4wcky2lDhs+KuzeszebfZvz2B/LbYYOG5kFr7hkGoNdh449wpNP/Tms+nBNVt+cABePi0u0cUl24qQHw7Fjx6sCXEPDsTBt+uysXSnIxeOuuLJHOSgCAFwsagpwv5bKJVQAgLYuiQA3cNCwQhkAQFuVRIADAOAXAhwAQGIEOACAxAhwAACJEeAAABIjwAEAJEaAAwBIjAAHAJAYAQ4AIDECHABAYgQ4AIDECHAAAIkR4AAAEiPAAQAkRoADAEiMAAcAkBgBDgAgMTUFuJ07dwIAcIHlM1deTQEOAIBfnwAHAJAYAQ4AIDECHABAYgQ4AIDECHAAAIkR4AAAEiPAAQAkRoADAEhMmwlw27d/E67sdFX44YeDhTpoyt69+7NzJ+ravU+4ceDQMHfe/EI7SEUcBx+cOjNc0q5T6H1N/3D69E+FNkDr1mYCXLzhxsFq4aLFhTpoyp49+7Jz57LLu4YRv7srdOjYM9vPt4MUNDQcD0NuG5mdw2PH3Zc9mPz5mRcK7YDWrc0EuDhYPTB5WvZz06YthXpoTCnAde7aO9v//PMvBTiSNWHilOz8XbVqdbnslcV1ob7+x0JboPVqUwFu5cpV2c9H58wr1ENjSgGuXfsuYeDNt4VLL+scelx1baEdpOC6G27OzuctW7YV6oB0tIkA9+OPR0KnLr3CsWPHs2Ww7j37hhMnThbawZmUAlz7K7plsxfxnaEY4vLtIAV9+g4Q4OAi0CYC3LDho7L3PDp27hU6dOzxn3c/7p1UaAdnkl9CjQ8C3Xr0DRs2bC60hdbuyaeeyc7n+CWGuL9t29fh8g7ds/M63xZovS76ALfj2++ywao0OB06VJ/NwkX5tnAmlTNwEyc9mM3AVZ5TkJL4rlt8AInn8P2TH862H3v8yUI7oHW76APc0/OfK7xwfueY8YUyaEwpwEVx6TR+g8+39kjZzp3fhztGjsnO6S7denulBBJ00Qc4AICLjQAHAJAYAQ4AIDECHABAYgQ4AIDECHAAAIkR4AAAEiPAAQAkRoADAEhMTQFu586dAABcYPnMlVdTgAMA4NcnwAEAJEaAAwBIjAAHAJAYAQ4AIDECHABAYgQ4AIDECHAAAIkR4AAAEiPAAQAkpkUC3ISJU0KHjj3DkNtGFup+C6dP/xSWLn0nfPHFxsyRI/8utIHmiOf12HH3VZVdcWWPMOJ3d4VL2nUqtIfW6sCBQz+fzz3Cpk1bymVxbOzZ67rQ/8Zbw6jR4wrHlOzduz9s3PjLcXnz/vin8P33u8NXX30dLr2sc1j693ez8uv7DSr3nz8GODctEuA++OCjnweCo2HVh2sKdb+FAwcOhv37DxTK4VycOHEy1L3xVmh/Rbeq82n3nr2hoeG4AEdSFi5aHKZMnREemf14uezo0YZw8uSpMHfe/CYD3KKXXw03DhxaKC95ccGi8vaw4aPC9BmPZturVq0u958/Bjg3LRLgSlpLgIuDRnzy+93Iu8PdYycW6qE5xtwzIftZV/dmYQZBgCMlX27YFC7v0D1bnbi6T79CfWMBrr7+cHjvvfez4Nf7mv7Z9oYNmwvt+g0YnF0vcWZ6xsw54dSp04X+88cA56ZNBLj4xFfajjfZXbv2FNpAU/bt2x/ate+SbdfX/5jd/CrrBThSMnPWnDB+wuRs+0xhqrEAt2XLtuxhuHvPvtlMdNx+6ulnC+3uf+Dh8M67K8Lf3343C4hr1n5S6D9/DHBu2kSAqxSn/ePSQb4cmvLCiwuzG1a86UVduvWuqhfgSMWxY8dD5669w8BBw7Jzedjto8Lu3Xur2jQW4ErOZQl16kOzCn0JcFC7NhHgtm7bni0ZHD9+IptFifv5NtCYz9atz86bfft+KJfF9+HeWrqsvC/AkYrfjx4bZlW89xZde/3AbDm1tF9rgJv/p+ez5db4rmicrZvz2B+r6gU4qF2bCHBRHGzistebb71dqIOmPPTwrDD6rnsL5fH9ntK2AEcq4rdCP1//ZVVZfED5+JPPyvtnC3BnE6+FKM5av/b6kmzWr7JegIPatWiAa20OHqwvlAEApKZNBTgAgIuBAAcAkBgBDgAgMQIcAEBiBDgAgMQIcAAAiRHgAAASI8ABACRGgAMASIwABwCQGAEOACAxAhwAQGIEOACAxAhwAACJEeAAABIjwAEAJEaAAwBIjAAHAJCYFg1wx44dL5T9lk6f/qlQBufi+PET4dSp04Vy/jecOHGyUEbr1tBwrFDGb6uhoXXdN2m9WiTAbdiwOQweMiK0a98lPPb4k+HgwfpCm1/bhIlTQtfu14Sbb7k9fPrpunJ5vOksX7EyvLhgUeGY5vjhh4Phyk5XZXpcdV0YccddYdWHa6r6v3vsxPPuv2Txq2+ELt16F8p3fPtdeOrpZwvlXHgffrQ2XHFlj3B5h+7Zv2mp/NCh+vDK4rrsnM8f01ylc6hj515h/B8e+Pl63FHof926LwrHnauhw0YWyj5btz48PG129nvzdc314NSZoXPX3uGG/rcIcgmID9ezZj8eLmnXKVzdp19VXRwPaxmz8mNi5XgYlc63/HHnKva/cuWqQnnpWqz1erlv0tTC9fL3t98Nva/pH265dURY8NLL5zUpcMvg4dln79q9Txg4aFhYuGhxVf+XXta53H/+WKjUIgEu3uQOHDiUbT/73IIw4KYhhTa/piefeqZ8oZ08eSr06t0v/G3J0rBjx86wceOWrPy5518qHFfpkZ8Hu3xZtH//gWwQ/OKLjdn+0aMNof0V3bLtUv9DbhvZZP+LXn413DhwaKG8ZNPmraFDxx7hr399rar8gw8+CkeOHC0MkFx4w4aPCuPGTyrvb9/+TRae4/buPXuzp+Z4HuSPqxQDTrw55sujeM2Utlev+STra9++/dnNrtT/2W5IjfVdEm8UU6bOqDqX4/kar4m58+aHUaPHFY4p2bx5W6N/vu++21W+3qN7x99faEPrUTq/4r9pqWzylOnZzzhmxZ+1jFlxTCyNh1EcD5ctW55tr1q1uny+5Y/L958vqxQfEureeCvrO/6+Unm8XkrXYlPXS1PXYhSvleEj7syul8ryGL5K278fPTYLwfljo6Y+f78Bg6vCcRxb4s/4IJ7vP38sVGqRAFdp1iOPhakPzSqU/5pG31l9Y4qzG/EGXFnW1GAVNTfAxQEqf6OrZTCMZj/6RLj/gYezsPbll78MjCUCXMuKS6YxQMdZ0MryGLBK2xcywMWbW3zIqHy6vxAB7qabh4Y1az/JnvzzdbUEuErxM5/t5sxv6/kX/hJ6XHVt1fn1+fovq9rUMmblA1w8b7755tuqNmc7R5oKQNGKFf/IPv/tI0YXZqouRICL10pd3ZvZ9RJfm8jXR3Fi4q2lywrlUVOfvzLAHThwMJt1z7eJfuuJD1q/Fg9wnbr0ypZU8+W/pp69riuU5TU2WL333vuZO8eML29X1pcCXHyKik9Pcfo7ToNXtmlsMKyvP5z1F5/y4rR83D7T31Vc+i2FtBkz5xTqBbiWFQN//Dfeum17oa6kqQD3r399nv3bxhAYXymI2/n3XOJ5M+aeCZn4753/XY0FuFLfUanv/DkafblhU7b0G296+SWzqKkAF2+W8YYT/3yx7/iQkm+zadOW8NC0R0KfawZkDxr5elqPuDQ4fsLkQnmlWsasOCbG8TCey3FMzI+HUWMBrnT+xv5L2/n+o9h3/BlDVv8bb62qayrANedajOK1Ul//Y3a9vPPuikL9a68vCX2vu+nnc/3fVeXN+fwxwEUjfndXNoN4pjG91H++HCq1WID797+PhluH3lEo/y3kP8e+fT+EvXt/mT2JzjRYVWruDFy84K+9bmBVm8YGw5KmnmajXr1vyAbcKP6ut5e9V1UvwLWseC7Hv/e47F5ZHgf40nZTAa6kqaf+yhm477/fnQW6yhtQYwGuUmN9x/ed4u+O79vEc2jY7aPC7t17q9o0FeCi5s7ARU31w2/viblPZ+Grsqy0dFpSy5iVn4GL42G+r8YCXElTM1gvvLgwCz6lMTH/bnBTAa6kqWsxXi+layWK12Ll9bL95we6JW++XTiuUlOfP7+Eml+h6taj71n7h6hFAlx8PyHOWFW+M/RbqnxPIS6HxSebV1/7W1Wb/ACT19wAFw0Z+ruqNrUMhvH9p+dfWBher1uSGXvvpDBy1D1VbQS4lheXM+Iydmk/vv/21Vdfl/cvZICLwTDeoCqDei0BLr5/FG8KpXMoeubZBVVtaglwW7Zsq5rFyIcDWpf3lr+f/VtWhraJkx6salPLmJUPcHE8nDa9+ksLtQS4+EWZ+KWZ0rkcA2l8l7NUX2uAi9dL5bUSA1fpeokP/nGWOX9MXlOfPx/gKv8uYv8v/eWvhWPgTFokwMWLJ2/ZO8sL7X5NgwbfHi67vGs23b527aeF+qYGq6aUAlwUnwQfmDwtvL/yg6o2ZxsMG5PN5l1fPZsXxYFz/p+eL+8LcL+OeA7Hcyg+keffq2xOgGtK5bXy33Pmlb9cU9KcANeY+Hnz7zjFb4h//Mln5f2zBbizid9a7NTl6uzmFpfZ8vW0LvH/DBAfsON5EMN9vv58x6woPybmx8PobAGuKaPvurdQFpcjS9vNCXCN2bVrT3a9VJbFP0/pesnf187nmo8BLh4XH9LiREdcLo3l8R3bfN9xtSh/PJS0SIBrrbybQ63ija+xl5rburjUfD7/WwV+O/El+nwZkIY2FeAAAC4GAhwAQGIEOACAxAhwAACJEeAAABIjwAEAJEaAAwBIjAAHAJAYAQ4AIDE1BbidO3cCAHCB5TNXXk0BDgCAX58ABwCQGAEOACAxAhwAQGIEOACAxAhwAACJEeAAABIjwAEAJKZFA9yJEycLZQAA1KZFAtzmzdvCg1Nnhs5de4en5z8nyAEAXEAtEuB69rouzJr9eDh0qD70ve6msHzFykIbAADOT4sEuEq3Dr0jzJ03v1AOAMD5abEAt2nTlvDQtEfC2HH3hSNHjhbqAQA4Py0W4HZ8+11Y8NLL4fp+g8L69RsK9QAAnJ8WCXBx5q2h4Xi2/criutD7mv6FNgAAnJ8WCXAdOvYIf37mhZ9D3LEweMiIMOXB6YU2AACcnxYJcKvXfBLuHjsxdOpydXj8iadCff3hQhsAAM5PiwQ4AABajgAHAJAYAQ4AIDECHABAYgQ4AIDECHAAAIkR4AAAEiPAAQAkRoADAEiMAAcAkBgBDgAgMQIcAEBiBDgAgMQIcAAAiRHgAAASI8ABACRGgAMASIwABwCQGAEOACAxAhwAQGIEOACAxAhwAACJEeAAABIjwAEAJEaAAwBIjAAHAJAYAQ4AIDECHABAYgQ4AIDECHAAAIkR4AAAEiPAAQAk5oIEuK1bvworV64qlB86VB8GDxkR1q37olDXlOkzHg1XdrqqLF8PANCW1RzgTpw4Gbr37BvaX9Et7N9/oFz+2br1YfeeveGSdp3OOcANuPHWQhkAAP9Rc4BbseIf4eo+/cLtI0aHBS+9XKg/nwDXuWvv8HrdkrDkzbdDff3hQj0AQFtWc4Abc8+EMHfe/FBX92bof4aZs3MNcA0Nx7Jj7hozPnTo2CMLh/k2AABtWU0B7oUXF2ZLp+MnTM506dY7TJs+u6pNYwFu1YdrMpXLrmfyyOzHC2UAAG1ZTQHuhv63hAenzsyWO6Mn5j4dOnXpVdWmsQDXmC1btoXHHn+yvH/fpKmFNgAAbVlNAa5d+y5h374fyvvxCw3devStanOuAS720at3v+zn2rWfZu/D5dsAALRlNQW4lnT48JFw8uSpQjkAQFvXagMcAABnJsABACRGgAMASIwABwCQGAEOACAxAhwAQGIEOACAxAhwAACJEeAAABIjwAEAJEaAAwBIjAAHAJAYAQ4AIDECHABAYgQ4AIDECHAAAIkR4AAAEiPAAQAkRoADAEiMAAcAkBgBDgAgMQIcAEBiBDgAgMQIcAAAiRHgAAASI8ABACSmpgB3y+Dh4cpOV2UGDhoWFi5aXFX/2br1YfwfHigc1xyxz5UrVxXKX1lcFwYPGVEoPx+lz15y6tTpQhsAgNampgDXb8Dg8OKCReX9YcNHhekzHg1HjzaEVatWh5MnT4VRo8cVjjubEydOhro33grtr+gW9u8/UC6PgbCh4Xi4pF2nwjF5DQ3HCmV58fPnywAAWrsLFuAOHDgYOnbuFV6vW1LV5nwC3IoV/winT/8Ubh8xOix46eWquuYGuPr6H8OgwbeHpUvfyQJhvj6K/X/00drCzCEAQGtWc4CLxtwzIZstmzFzTmEZ8nwCXOwv/qyrezP0v/HWqrrmBrjotdeXZMutvXrfEA4erC/UX3pZ5zDktpFh4M23FYIiAEBrVXOAq1xCnfrQrEJgy++XrPpwTSY/O/bCiwuzMDh+wuRMl269q+qbCnBffLEx6/Orr77O9uPsWuwjvt+2ddv2QvtKMcxt2ry1UA4A0Npc0AA3d978cH2/QVVtGgtwjbmh/y3hwakzs6XY6Im5T2fv1JXqmwpwlY4c+Xfo3rNveHr+c1Xv0VX6178+L2/HPjds2FxoAwDQ2tQc4Ob/6flQX384vL3svSwwzXnsj1VtziXAxS8ptGvfJezb90O5LM7QvbV0WXm/+QHuaNY2X17p1qF3hN2792bLq336DgjHjjXdHgCgNagpwF0M4pclYgDNlwMAtFZtPsABAKRGgAMASIwABwCQGAEOACAxAhwAQGIEOACAxAhwAACJEeAAABIjwAEAJEaAAwBIjAAHAJAYAQ4AIDECHABAYgQ4AIDECHAAAIkR4AAAEiPAAQAkRoADAEiMAAcAkBgBDgAgMQIcAEBiBDgAgMQIcAAAiRHgAAASI8ABACTmggW4U6dOF8po3NGjDYUyAIDmqDnAffjR2vD70WPD5R26h7vHTgy7du0p1x06VB8GDxkR1q37onDc2dw3aWoYOmxkofyzdevDw9NmF8qb65bBw8OVna7KDBw0LCxctLiqPvY//g8PFI47HydOnAzLV6wMLy5YVFVe98Zb4dLLOoc+fQeEDz74qHAcAEBTagpww4aPCuPGTyrvb9/+TWjXvku2HYPQ7j17wyXtOp1XgBs+4s4wZeqM8Mjsx8tlcdbq5MlTYe68+YX2lRa9/Gq4ceDQQnnUb8DgqkAV/wzTZzya9b1q1eqs/1GjxxWOy1u9+uMsoOXLS3bs2Bk2btySbT/3/Evl8ief+nPof+Ot5f2+191UOBYAoCk1BbgOHXuExa++UVW2fv2Gqv3zDXB1dW+GNWs/CV279ynUXagAd+DAwdCxc6/wet2SqjbNCXDDbh8VevW+IZtlzNflVQa4ByZPC5OnTC/vjxx1T6E9AEBTagpwMZxt/3pHoTzf5kwBLgaXkb+/O3zy6WeFupmz5pS3zxTWzlQWbdmyLVzfb1Do3rNvaH9Ft2z7qaefrWoTA9z9Dzwc3nl3RTbzdnWffllQrGxzpgAX+46fNzp8+Ei5/Ntvvws333J7tiSaP6akMsCNufsP4fEnnirvjx13X6E9AEBTag5wf1uytKps587vC23OFOBWfbgms3//garyY8eOh85de4fxEyZn4kzX7t17q9o0FuBKmjsDF019aFYhsOX3o/r6w+XPXFo63br1q9ClW+/sHcCm3mWrDHD3T344zJj5S0CNx+bbAwA0paYAN+CmIdlsVml/x7ffld+BK2kswDVm2bLloVuPvtmyZskzzy6oanMhA1zsK87UVbY5U4DLi190iLN8McTl6/Kq34F7piq0eQcOADhXNQW4aNk7y7NlyLiEOPrOceG773dV1Z9LgIvfYI39fL7+y6ryGAo//uSXpdazBbimxAAXP1N055jx4bXXl2SzfpVtmhPgzkVlgIvie4Mx/MWl3v95/5+F9gAATak5wJUcP36iUEbj4hco8mUAAM1xwQIcAAC/DgEOACAxAhwAQGIEOACAxAhwAACJEeAAABIjwAEAJEaAAwBIjAAHAJAYAQ4AIDECHABAYgQ4AIDECHAAAIkR4AAAEiPAAQAkRoADAEiMAAcAkBgBDgAgMQIcAEBiBDgAgMQIcAAAiRHgAAASI8ABACRGgAMASIwABwCQmP8Dhsh8hC4grqAAAAAASUVORK5CYII=>