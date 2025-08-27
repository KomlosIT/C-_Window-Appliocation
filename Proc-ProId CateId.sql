create proc product_by_id @product_id nvarchar(50)
as
	begin
		select * from production.products where product_id=@product_id
	end