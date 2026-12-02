
% FourierSeries2

%  complex form of Fourier series
%  - H&K section 17.5 equation 25

% pulse train of fig. 17-8

T = 0.4; % time for 1 period
f0 = 1 / T;

t0  = T / 6; % time of rising edge
tau = T / 16; % pulse width, (T / 5) to match book

N = 257;
t = linspace (0, T, N);
dt = t (2) - t (1);

%%%%%%%%%%%%%%%%%%%%%%%%%%%

% one period of pulse train

rising = round (t0 / dt);       % index of rising edge
if rising == 0, rising = 1; end

falling = rising + round (tau / dt); % index of falling edge 
width = falling - rising + 1;

signal = zeros (1, N);
signal (rising:falling) = ones (1, width);

clf ; plot (t, signal); hold on

%%%%%%%%%%%%%%%%%%%%%%%%%%%

K = 0 : 16; % 64;

coefs = zeros (1, length (K));

for k = K,
	arg = k * 2 * pi * f0 * t;
	sinusoid  = cos (arg) - j * sin (arg);
	integrand = signal .* sinusoid;

	% plot (t, real (integrand), 'r');
	% plot (t, imag (integrand), 'g');

	% plot (t, real (sinusoid), 'r');
	% plot (t, imag (sinusoid), 'g');


	coef = NumericalIntegration1 (integrand, dt) * (1 / T);
	% coef = (1 / T) * NumericalIntegration1 (integrand, dt);


	% c1 = NumericalIntegration1 (integrand, dt);
	% coef = (1 / T) * c1; % NumericalIntegration1 (integrand, dt);

	coefs (k+1) = mag (coef);
end

% coefs (1) = DC = width / (N - 1)
freqs = 0 : 1 : length (coefs) - 1;
figure ; plot (freqs, coefs / coefs (1), '*', 'Size', 0.2)

