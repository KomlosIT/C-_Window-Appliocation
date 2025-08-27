create proc product_list @product_id nvarchar(50), @brand_id nvarchar(50), @category_id nvarchar(50)
	as
		begin
			select
				p.product_id, p.product_name, b.brand_name, c.category_name,p.model_year, p.list_price
			from 
				production.products p
				left join production.brands b on b.brand_id=p.product_id
				left join production.categories c on c.category_id=p.product_id
			where
				p.product_id = case when @product_id='' then p.product_id else @product_id end
				and p.brand_id = case when @brand_id='' then p.brand_id else @brand_id end
				and p.category_id = case when @category_id='' then p.category_id else @category_id end
		end
