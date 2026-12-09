
if exists ('colorIndex') == false,
	colorIndex = 1;
	disp ('initializing')
end
	
	
A = 1:10;

for a = A,
	disp (sprintf ('a = %d, colorIndex = %d', a, colorIndex))
	
	switch colorIndex
		case 1
			color = 'r';
			colorIndex = colorIndex + 1;
		case 2
			color = 'g';
			colorIndex = colorIndex + 1;
		case 3
			color = 'b';
			colorIndex = colorIndex + 1;
		case 4
			color = 'k';
			colorIndex = 1;
	end
end
