


t = linspace (0, 2 * pi, 12);
y = cos (t); 

first = 1;
last = length (y);

weightByOne  = [first, last];
weightByFour = (first + 1) : 2 : (last - 1);
weightByTwo  = (first + 2) : 2 : (last - 2);

y (weightByOne)
y (weightByTwo)
y (weightByFour)