--create store procedure 1
create proc brand_sp_ins @brand_id nvarchar(50), @brand_name nvarchar(50),@event_name nvarchar(50)
as
	begin
		declare 
			@status nvarchar(50)='Succeed', 
			@message nvarchar(50)='Your transaction is completed!'
		begin try
			if(@event_name='save')
			begin
				insert into production.brands values(@brand_name)
			end
			else if(@event_name='update')
			begin
				update production.brands set brand_name=@brand_name where brand_id=@brand_id
			end
			else if(@event_name='delete')
			begin
				delete from production.brands where brand_id=@brand_id
			end
			else
			begin
				set @status='Error'
				set @message='Invalid event!'
			end
		end try
		
		begin catch
			set @status='Error'
			set @message='Something went wrong!'+ERROR_MESSAGE()
		end catch
		select @status as status, @message as message
	end
--create store procedure 1
go
create proc brand_sp_sel @brand_id nvarchar(50)
	as
		begin
			select * from production.brands 
			where brand_id=case when @brand_id=''then brand_id else @brand_id end
		end