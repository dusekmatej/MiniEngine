# Rulebook for "good" code

### HEAP
- No creation of classes inside of Update or Render, this will "pause" the GC and it will be allocated to heap, every heap allocation needs to be while loading the level
- LINQ - Almost every LINQ action uses, delegates, loops and simmilar things
- Strings in every frame, every string is a new object in memory

### CPU Cache - In Future
The CPU is a lot faster than RAM, when CPU needs to get something from memory it waits a lot (cache miss). That's why the CPU loads the data in blocks (cache lines) 
- **Fast Code**
    - Data lies next to each other, when you create array or list filled with structs, and then try to get something from it, the cpu automatically pulls not just the target \[0] but it pulls also \[1] \[2]. That means we should optimize theese arrays so the cache lines are most optimal
- **Slow Code**
    - Dictionaries, HashSets, LinkedLists the data are all over the ram, going trough big Dictionaries is a lot slower than going trough Array


### NOTE
When this project will come to a certain level, I need to do revision for theese issues, the possible issues will be added as I will be encountering them. However for easier revision it is necessary to write good performance code right now.

### Performance learning notes
- Span\<T> - I could try to reimplement the component system with Span\<T>, quick explanation: You have a phone and you need to take a photo of building, when you move, it costs time and energy, but you can zoom (ignoring image degradation coming with zoom), so zooming is easier, this is exactly like that, you can select a part of data in which you need to find something, so I could technically go and see that I want component that is for example 55 and say that the code should go only trough 30-80, and with 100 components this is twice more efficient, the challenge I realize is that in the components field you can have 55 in the start, so we should try to find a way to implement this, it could save a lot of performance and with ComponentSystem where in a big game could be thousands or hunderths of thousands components sorting trough half of components would **significantly** help.