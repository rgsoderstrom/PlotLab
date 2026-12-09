
if exists ('colorIndex') == false,
	colorIndex = 1;
	disp ('initializing')
end
	
	
A = 1:10;

for a = A,
	disp (sprintf ('a = %d, colorIndex = %d', a, colorIndex))
	
	if colorIndex == 1,
		color = 'r';
		colorIndex = colorIndex + 1;
	elseif colorIndex == 2,
		color = 'g';
		colorIndex = colorIndex + 1;
	elseif colorIndex == 3,
		color = 'b';
		colorIndex = colorIndex + 1;
	else
		color = 'k';
		colorIndex = 1;
	end
end
