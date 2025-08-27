create proc category_sel @category_id nvarchar(50)
	as
		begin
			select * from production.categories
			where
				category_id=case when @category_id='' then category_id else @category_id end
		end