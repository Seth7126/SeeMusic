using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Threading.Tasks;
using NatML.API.Graph;
using NatML.API.Types;

namespace NatML.API.Services
{
	// Token: 0x02000063 RID: 99
	public sealed class UserService : Object
	{
		// Token: 0x060004B5 RID: 1205 RVA: 0x0001629C File Offset: 0x0001449C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1123373, XrefRangeEnd = 1123388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<User> Retrieve(string username = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(username);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UserService.NativeMethodInfoPtr_Retrieve_Public_Task_1_User_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<User>>(intPtr3) : null;
			}
		}

		// Token: 0x060004B6 RID: 1206 RVA: 0x0001630C File Offset: 0x0001450C
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UserService(IGraphClient client)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UserService>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(client);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UserService.NativeMethodInfoPtr__ctor_Internal_Void_IGraphClient_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004B7 RID: 1207 RVA: 0x00016370 File Offset: 0x00014570
		// Note: this type is marked as 'beforefieldinit'.
		static UserService()
		{
			Il2CppClassPointerStore<UserService>.NativeClassPtr = IL2CPP.GetIl2CppClass("NatML.Runtime.dll", "NatML.API.Services", "UserService");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UserService>.NativeClassPtr);
			UserService.NativeFieldInfoPtr_client = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UserService>.NativeClassPtr, "client");
			UserService.NativeMethodInfoPtr_Retrieve_Public_Task_1_User_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UserService>.NativeClassPtr, 100663669);
			UserService.NativeMethodInfoPtr__ctor_Internal_Void_IGraphClient_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UserService>.NativeClassPtr, 100663670);
		}

		// Token: 0x060004B8 RID: 1208 RVA: 0x00002833 File Offset: 0x00000A33
		public UserService(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x060004B9 RID: 1209 RVA: 0x000163DC File Offset: 0x000145DC
		// (set) Token: 0x060004BA RID: 1210 RVA: 0x00016410 File Offset: 0x00014610
		public unsafe IGraphClient client
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UserService.NativeFieldInfoPtr_client);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IGraphClient>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UserService.NativeFieldInfoPtr_client), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040002E5 RID: 741
		private static readonly IntPtr NativeFieldInfoPtr_client;

		// Token: 0x040002E6 RID: 742
		private static readonly IntPtr NativeMethodInfoPtr_Retrieve_Public_Task_1_User_String_0;

		// Token: 0x040002E7 RID: 743
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_IGraphClient_0;

		// Token: 0x02000064 RID: 100
		[ObfuscatedName("NatML.API.Services.UserService/<Retrieve>d__0")]
		public sealed class _Retrieve_d__0 : ValueType
		{
			// Token: 0x060004BB RID: 1211 RVA: 0x00016438 File Offset: 0x00014638
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1123284, XrefRangeEnd = 1123367, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UserService._Retrieve_d__0.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060004BC RID: 1212 RVA: 0x00016480 File Offset: 0x00014680
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1123367, XrefRangeEnd = 1123373, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UserService._Retrieve_d__0.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060004BD RID: 1213 RVA: 0x000164E0 File Offset: 0x000146E0
			// Note: this type is marked as 'beforefieldinit'.
			static _Retrieve_d__0()
			{
				Il2CppClassPointerStore<UserService._Retrieve_d__0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UserService>.NativeClassPtr, "<Retrieve>d__0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UserService._Retrieve_d__0>.NativeClassPtr);
				UserService._Retrieve_d__0.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UserService._Retrieve_d__0>.NativeClassPtr, "<>1__state");
				UserService._Retrieve_d__0.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UserService._Retrieve_d__0>.NativeClassPtr, "<>t__builder");
				UserService._Retrieve_d__0.NativeFieldInfoPtr_username = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UserService._Retrieve_d__0>.NativeClassPtr, "username");
				UserService._Retrieve_d__0.NativeFieldInfoPtr_field_Public_UserService_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UserService._Retrieve_d__0>.NativeClassPtr, "<>4__this");
				UserService._Retrieve_d__0.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UserService._Retrieve_d__0>.NativeClassPtr, "<>u__1");
				UserService._Retrieve_d__0.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UserService._Retrieve_d__0>.NativeClassPtr, 100663671);
				UserService._Retrieve_d__0.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UserService._Retrieve_d__0>.NativeClassPtr, 100663672);
			}

			// Token: 0x060004BE RID: 1214 RVA: 0x00004243 File Offset: 0x00002443
			public _Retrieve_d__0(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060004BF RID: 1215 RVA: 0x00016597 File Offset: 0x00014797
			public _Retrieve_d__0()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UserService._Retrieve_d__0>.NativeClassPtr))
			{
			}

			// Token: 0x1700016D RID: 365
			// (get) Token: 0x060004C0 RID: 1216 RVA: 0x000165AC File Offset: 0x000147AC
			// (set) Token: 0x060004C1 RID: 1217 RVA: 0x000165D4 File Offset: 0x000147D4
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UserService._Retrieve_d__0.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UserService._Retrieve_d__0.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x1700016E RID: 366
			// (get) Token: 0x060004C2 RID: 1218 RVA: 0x000165F8 File Offset: 0x000147F8
			// (set) Token: 0x060004C3 RID: 1219 RVA: 0x0001662C File Offset: 0x0001482C
			public unsafe AsyncTaskMethodBuilder<User> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UserService._Retrieve_d__0.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<User>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UserService._Retrieve_d__0.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700016F RID: 367
			// (get) Token: 0x060004C4 RID: 1220 RVA: 0x00016654 File Offset: 0x00014854
			// (set) Token: 0x060004C5 RID: 1221 RVA: 0x0001667D File Offset: 0x0001487D
			public unsafe string username
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UserService._Retrieve_d__0.NativeFieldInfoPtr_username);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UserService._Retrieve_d__0.NativeFieldInfoPtr_username), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000170 RID: 368
			// (get) Token: 0x060004C6 RID: 1222 RVA: 0x000166A4 File Offset: 0x000148A4
			// (set) Token: 0x060004C7 RID: 1223 RVA: 0x000166D8 File Offset: 0x000148D8
			public unsafe UserService field_Public_UserService_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UserService._Retrieve_d__0.NativeFieldInfoPtr_field_Public_UserService_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UserService>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UserService._Retrieve_d__0.NativeFieldInfoPtr_field_Public_UserService_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000171 RID: 369
			// (get) Token: 0x060004C8 RID: 1224 RVA: 0x00016700 File Offset: 0x00014900
			// (set) Token: 0x060004C9 RID: 1225 RVA: 0x00016734 File Offset: 0x00014934
			public unsafe TaskAwaiter<User> __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UserService._Retrieve_d__0.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<User>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UserService._Retrieve_d__0.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040002E8 RID: 744
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x040002E9 RID: 745
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x040002EA RID: 746
			private static readonly IntPtr NativeFieldInfoPtr_username;

			// Token: 0x040002EB RID: 747
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_UserService_0;

			// Token: 0x040002EC RID: 748
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x040002ED RID: 749
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x040002EE RID: 750
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}
	}
}
