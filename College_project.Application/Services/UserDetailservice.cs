//using AutoMapper;
//using College_project.Application.Dtos;
//using College_project.Application.Interfacies.IServices;
//using College_project.Domain.Entities;
//using College_project.Domain.Interfacies.IRepositories;
//using System;
//using System.Collections.Generic;
//using System.Text;

//namespace College_project.Application.Services
//{
//    public class UserDetailservice : IUserDetailsService
//    {
//        private readonly IMapper mapper;
//        private readonly IUserDetailsRepository userDetailsRepository;

//        public UserDetailservice(IMapper mapper,IUserDetailsRepository userDetailsRepository)
//        {
//            this.mapper = mapper;
//            this.userDetailsRepository = userDetailsRepository;
//        }
//        public bool Deleteuserdetails(int id)
//        {
//            var data=userDetailsRepository.Deleteuserdetails(id);
//            return(data);
//        }

//        public List<UserDetailsDto> GetAll()
//        {
//           var data=userDetailsRepository.GetAll();
//            return mapper.Map<List<UserDetailsDto>>(data);
//        }

//        public UserDetailsDto GetUserDetailsbyid(int id)
//        {
//            var data=userDetailsRepository.GetUserDetailsbyid(id);
//            return mapper.Map<UserDetailsDto>(data);
//        }

//        public int Insertuserdetails(UserDetailsDto dto)
//        {
//            var data = mapper.Map<UserDetails>(dto);
//            return userDetailsRepository.Insertuserdetails(data);
//        }

//        public UserDetailsDto Updateuserdetails(int id, UserDetailsDto dto)
//        {
//            var data = userDetailsRepository.GetUserDetailsbyid(id);
//            if(data == null)
//            {
//                return null;
//            }
//            mapper.Map(dto, data);
//            var result=userDetailsRepository.Updateuserdetails(data);
//            return mapper.Map < UserDetailsDto >(result);

//        }
//    }
//}
