Declare @json nvarchar(max)
set @json = '[
	{"ProductId":"P0001","ProductName":"Pesi"},
	{"ProductId":"P0002","ProductName":"Pesi II"}
]'

select * from openjson(@json)
with(
	ProductId nvarchar(50),
	ProductName nvarchar(50)
)