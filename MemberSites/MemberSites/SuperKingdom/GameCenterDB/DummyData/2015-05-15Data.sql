USE [GameCenterDB]
GO


Update dbo.PaymentAccount set CreatedDate='2015-04-01', UpdatedDate='2015-04-01'
go 


insert into dbo.PaymentStatus (Code, Name, Names) values ('Approved', 'Approved', 'en-us=Approved;')
go 

insert into dbo.PaymentStatus (Code, Name, Names) values ('Rejected', 'Rejected', 'en-us=Rejected;')
go 