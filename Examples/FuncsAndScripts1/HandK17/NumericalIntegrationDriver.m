
% NumericalIntegrationDriver.m - test driver for integrate function

x0 = 2; 	% start
x1 = 3;		% end
N  = 65;	% number of points, must be odd and 5 or more
	
figure (1) ; clf ;

x = linspace (x0, x1, N);
dx = x (2) - x (1); % interval width

y = x .* x;

% n = 1;
% k = 2;

% y1 = sin (n * x);
% y2 = sin (k * x);
% y  = y1 .* y2;

clf 
plot (x, y) ; hold on ; plot (x, y, '*', 'r', 'Size', dx / 6);
results = NumericalIntegration1 (y, dx);
disp (sprintf ('Results = %3.3f', results));
