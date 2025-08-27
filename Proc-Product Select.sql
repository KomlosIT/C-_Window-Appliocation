create proc product_sel @category_id nvarchar(50), @brand_id nvarchar(50)
	as
		begin
			select * from production.products
			where category_id=case when @category_id='' then category_id else @category_id end
			and brand_id=case when @brand_id ='' then brand_id else @brand_id end
		end