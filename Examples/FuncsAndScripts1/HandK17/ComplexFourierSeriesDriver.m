
% ComplexFourierSeriesDriver

%  test complex form of Fourier series
%  - H&K section 17.5 equation 25

% pulse train of fig. 17-8

T = 0.4; % time for 1 period
f0 = 1 / T;

t0  = T / 6; % time of rising edge

N = 257;
t = linspace (0, T, N);
dt = t (2) - t (1);

%%%%%%%%%%%%%%%%%%%%%%%%%%%

% one period of pulse train

rising = round (t0 / dt);       % index of rising edge
% if rising == 0, rising = 1; end

Widths = [40 30 20 10]; %40 : -5 : 5; % in samples
% color = ['r', 'g', 'b', 'k'];

figure (1) ; clf ; hold on
figure (2) ; clf ; hold on

colorIndex = 1;
color = 'r';

for width = Widths,
	falling = rising + width; % index of falling edge 

	signal = zeros (1, N);
	signal (rising:falling) = ones (1, width);

	figure (1) ; 
	plot (t, signal); 

	K = 15;

	coefs = ComplexFourierSeries (signal, t, K);

	freqs = f0 * (0 : 1 : length (coefs) - 1);

	figure (2) ; 

	% if colorIndex == 1,
		% color = 'r';
		% colorIndex = colorIndex + 1;
	% elseif colorIndex == 2,
		% color = 'g';
		% colorIndex = colorIndex + 1;
	% elseif colorIndex == 3,
		% color = 'b';
		% colorIndex = colorIndex + 1;
	% else
		% color = 'k';
		% colorIndex = 1;
	% end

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


	plot (freqs, mag (coefs), color); % , '*', 'Size', 0.2) ; 
	% hold on
end

%%%%%%%%%%%%%%%%%%%%%%%%%%%


