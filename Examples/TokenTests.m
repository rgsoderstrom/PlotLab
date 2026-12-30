

% TokenTests.m, for utTokens

% lines beginning with # mark the start of the section
% with lines for a specific test.
	
	
	# AnnotatedStringAppend
	plot (1:10);
	a = axis;
	p = rand;
	% q = sin (12)
	% clear a b c
	% clear d e f;
	% q = rand (3);
	% axis equal
	% axis ([1 2 3 4]);
	% rand + 2
	
	% clear a b c
	% for a = 1:10,
	% while (b > 2)
	% startup
	% figure
	
	# AnnotatedString
	% Rotatf2D
	% Rotate2D

	% exponential
	p = 123e45;
	p = -23e-0.5;
	p = +24e+6.8;
	
	% BLOCK_2
	% BLOCK_T
	% axis + 2 

	% PlotTests2D_1
	% clf
	% clf ;
	% if A > B,
	% p = [1 ; (sqrt (5 * 3)) ; 7]
	% p=[1 ; 2 ; 3 ; 4 ; (sqrt (5 * 3)) ; 6 ; 7]
	% d = [1 ; (2 * 7) ; 3]'
	% y = z12' .* xyzx';
	% y = z12' .* xyzx'
	% z = A' + [1:2:20]';
	
	% a = b123 + 1;
	% d = sin ((10 - 7) / 7);
	% e = 22 / 7
	% e = 22 / 7;
 	% z = 3 + 4 * sin (P') * 5;
	% % a = b' + c' + d' + e';
	
	% d22 = 'zx+3v';
	% e = 'aaa' + 'bbb' + 'ccc' + 8;
	% z = 'a.a\'b';
	% a = b4';
	
	% ab12 = -123.456e-7;
	% p = 1:3:30;
	% q = [1 ; a ; 3];
	% b6 = (1, 2, 3, 4)';
	% abc123 = sprintf ('%d', [1 ; 2 ; 3]);
	% -12
	% ab = sprintf ('%f', sin (c));
	% c = sprintf ('aa \'bbb\' cc');
	
	# AnnotatedStringSet
	% clf
	% ;
	figure ; clf ; plot (1:10);
	figure ; clf ; plot (1:10)
	% if A > B, c = A * B; disp (c); end
	% if z + x, a = [1,2,3]
	% a = 4; b = a ^ 2; 
	% a = 4; b = a ^ 2; c = b ^ 2; d = c / 3; clear a b c
	
	
	
	
	% these handled in CleanStringQueue	
	% b = [ ...
	     % 3  ...
		 % 4  ...
		 % 5];
		 
	
	# TokenParsing
	a = length (b);
	length (b);
	% get = get + 1;
	% a (6);
	% x >= 3;	
	% f1 = x + 7;
	% z = f1 (8);
	% [aa, ss] = f2 (10, 20);
	% a = b >= 3 && c <= 7;
	% z = sin (1.234);
	% f1 (2, 3)
	% a = f1 (3, 4) + 8;
	% c = [(1, 10, 100) ; (2, 20, 200) ; (3, 30, 300)]
	% d = [1, 10, 100 ; 2, 20, 200 ; 3, 30, 300]
	% b'
	% b (:)
	% b (:) + b (:) + 7
	% b (4 : (length (a)))
	% b (3 : end)
	% c (4, 5)
	% c (3:end, 7 : end) = 567;
	
	% b = ~1;
	% b (2) = 4
	% b (end + 1) = 9

	% a (3, 4)
	% b (5, :)
	% a = sprintf ('%3d', 123);
	% disp (a);
	% a = '%3d'
	% '%3d'
	% p = [1 ; 2 ; 3 ; 4 ; 5 ; 6 ; 7];
	% z = 987 * 23;
	% z = -987;
	% c = ~c123 & 1;
	% rand
	% n = rand
	% d = 5 * 7;
	% y = -b + -c + +d + ee;
	% d = -3 * -sin (4);
	% t1 = [1 2 3]' + (4 : 6)' + [7:9]' + dd' + c123;
	% t1
	% b6 = (1, 2, 3, 4)';
	% a4 = [1, sqrt (2), -3]'
	% zz = 'asd' + 'fg';

	# TokenUtils
	% semi
	% [2;sin (z) ; 6^2]
	% [[1:3]; [2:4] ; [3:5] ]
	% [(1 ; 3) ; [2 ; 4] ;[3 ;5] ]

	% comma
	% [Abc, 456, 789]
 	% [1,2,3]
	% [11, 12 , 13]
	% ['a,aa', 'sss']
	% ['a:aa', 'sss']

	% space
	% [4 sqrt(5) 6]
	% [4 (sqrt (5)) 6]

	% colon
	% [1 : 3 : 20]
	% [1:ZZ:sqrt (22)]
	% [1 : ZZ : sqrt (22)]
	


	%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%
	%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%
	%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%
	
	% Archive

	% clear all
	% figure
	% [1 : 3 : 20]
	 
	% a = 8;
	% b = 9;
	% c = a + b % results

	
	% A = 1:9
	
	% s = 2 * 3
	
	% clear a b c
	
	% 
	% c = sin (3);
	

	% a = 7 + 8 + 9;
	
	% b = [3 ; 4; 5];
		 
	% strings
	% y = 'asdf';
	% y = 'as\'df';
	% s = sprintf ('%f', a);
	% 

	% transpose
	% z2 = c123';
	% z3 = dd3';	
	% a4 = [1, sqrt (2), -3]'   

	% decimal
	% z2 = .4;	
	% aa234 = 3.45 + 6.78;	
	% z = A.*b;
	% z4 = +.4;
	% z3 = 123.456;

	% unary
	% x = -7;
	% y = -c123;
	% z = c -7;
	% z = 5 -7;
	% a = c * -7;
	% b = 3 * -8 + -9 * +77
	% a = b -7;
	% x = -c123 (6);
	% a = -sin (3.14);
	% -c123 (11);
	% -321 + -c123 + -sin (22)
	% 12 + -77 + -sin (22)
	% 123 * -456
	% A & ~c123
	% A & ~a1
	% +321 + 18
	% ~321 + 18

	% sin(a);
	% [1: 3 : 22] ; % a comment
	
	% two-char operators
	% z2 = a ~= b;
	% z3 = A.*B;
	
	% a3 = (3^r) + 7;
	% y1 = a1 + b12;
	
	% z = [1, 2, 3];
	% x = [1 ; 2 ; 3];
	% c = [1 : 2];
	% v = [1  2  3];
	% y1 = sin (a1);
	% c = c123 (5);
	