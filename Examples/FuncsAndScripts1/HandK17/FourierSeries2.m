
% FourierSeries2

%  complex form of Fourier series
%  - H&K section 17.5 equation 25

% pulse train of fig. 17-8

T = 0.4; % time for 1 period
f0 = 1 / T;

t0  = T / 6; % time of rising edge
tau = T / 5; % pulse width, (T / 5) to match book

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

figure (1) ; clf
plot (t, signal); hold on

%%%%%%%%%%%%%%%%%%%%%%%%%%%

K = 15;

coefs = ComplexFourierSeries (signal, t, K);

freqs = f0 * (0 : 1 : length (coefs) - 1);

figure (2) ; clf
plot (freqs, mag (coefs), '*', 'Size', 0.2)

