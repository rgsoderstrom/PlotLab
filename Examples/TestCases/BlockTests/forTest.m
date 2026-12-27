

Widths = [40 30 20];
colorIndex = 1;

for width = Widths,
% width = 40;

	disp (width);
	% z = ones (1, width);
	
	% disp (color)
	% disp (colorIndex)
	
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

