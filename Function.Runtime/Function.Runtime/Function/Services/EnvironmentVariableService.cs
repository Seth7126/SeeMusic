using System;
using Function.Graph;
using Function.Types;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Threading.Tasks;

namespace Function.Services
{
	// Token: 0x02000023 RID: 35
	public sealed class EnvironmentVariableService : Object
	{
		// Token: 0x06000131 RID: 305 RVA: 0x00006258 File Offset: 0x00004458
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1140757, XrefRangeEnd = 1140772, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<Il2CppReferenceArray<EnvironmentVariable>> List(string organization = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(organization);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnvironmentVariableService.NativeMethodInfoPtr_List_Public_Task_1_Il2CppReferenceArray_1_EnvironmentVariable_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Il2CppReferenceArray<EnvironmentVariable>>>(intPtr3) : null;
			}
		}

		// Token: 0x06000132 RID: 306 RVA: 0x000062C8 File Offset: 0x000044C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1140772, XrefRangeEnd = 1140805, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<EnvironmentVariable> Create(string name, string value, string organization = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(organization);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnvironmentVariableService.NativeMethodInfoPtr_Create_Public_Task_1_EnvironmentVariable_String_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<EnvironmentVariable>>(intPtr3) : null;
		}

		// Token: 0x06000133 RID: 307 RVA: 0x00006368 File Offset: 0x00004568
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1140805, XrefRangeEnd = 1140829, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<bool> Delete(string name, string organization = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(organization);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnvironmentVariableService.NativeMethodInfoPtr_Delete_Public_Task_1_Boolean_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<bool>>(intPtr3) : null;
		}

		// Token: 0x06000134 RID: 308 RVA: 0x000063F0 File Offset: 0x000045F0
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EnvironmentVariableService(IGraphClient client)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EnvironmentVariableService>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(client);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnvironmentVariableService.NativeMethodInfoPtr__ctor_Internal_Void_IGraphClient_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000135 RID: 309 RVA: 0x00006454 File Offset: 0x00004654
		// Note: this type is marked as 'beforefieldinit'.
		static EnvironmentVariableService()
		{
			Il2CppClassPointerStore<EnvironmentVariableService>.NativeClassPtr = IL2CPP.GetIl2CppClass("Function.Runtime.dll", "Function.Services", "EnvironmentVariableService");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EnvironmentVariableService>.NativeClassPtr);
			EnvironmentVariableService.NativeFieldInfoPtr_client = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnvironmentVariableService>.NativeClassPtr, "client");
			EnvironmentVariableService.NativeFieldInfoPtr_Fields = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnvironmentVariableService>.NativeClassPtr, "Fields");
			EnvironmentVariableService.NativeMethodInfoPtr_List_Public_Task_1_Il2CppReferenceArray_1_EnvironmentVariable_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnvironmentVariableService>.NativeClassPtr, 100663346);
			EnvironmentVariableService.NativeMethodInfoPtr_Create_Public_Task_1_EnvironmentVariable_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnvironmentVariableService>.NativeClassPtr, 100663347);
			EnvironmentVariableService.NativeMethodInfoPtr_Delete_Public_Task_1_Boolean_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnvironmentVariableService>.NativeClassPtr, 100663348);
			EnvironmentVariableService.NativeMethodInfoPtr__ctor_Internal_Void_IGraphClient_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnvironmentVariableService>.NativeClassPtr, 100663349);
		}

		// Token: 0x06000136 RID: 310 RVA: 0x000025B8 File Offset: 0x000007B8
		public EnvironmentVariableService(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000137 RID: 311 RVA: 0x000064FC File Offset: 0x000046FC
		// (set) Token: 0x06000138 RID: 312 RVA: 0x00006530 File Offset: 0x00004730
		public unsafe IGraphClient client
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnvironmentVariableService.NativeFieldInfoPtr_client);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IGraphClient>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnvironmentVariableService.NativeFieldInfoPtr_client), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000139 RID: 313 RVA: 0x00006558 File Offset: 0x00004758
		// (set) Token: 0x0600013A RID: 314 RVA: 0x00006578 File Offset: 0x00004778
		public unsafe static string Fields
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EnvironmentVariableService.NativeFieldInfoPtr_Fields, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EnvironmentVariableService.NativeFieldInfoPtr_Fields, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x040000BB RID: 187
		private static readonly IntPtr NativeFieldInfoPtr_client;

		// Token: 0x040000BC RID: 188
		private static readonly IntPtr NativeFieldInfoPtr_Fields;

		// Token: 0x040000BD RID: 189
		private static readonly IntPtr NativeMethodInfoPtr_List_Public_Task_1_Il2CppReferenceArray_1_EnvironmentVariable_String_0;

		// Token: 0x040000BE RID: 190
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Task_1_EnvironmentVariable_String_String_String_0;

		// Token: 0x040000BF RID: 191
		private static readonly IntPtr NativeMethodInfoPtr_Delete_Public_Task_1_Boolean_String_String_0;

		// Token: 0x040000C0 RID: 192
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_IGraphClient_0;

		// Token: 0x02000024 RID: 36
		public sealed class CreateEnvironmentVariableInput : Object
		{
			// Token: 0x0600013B RID: 315 RVA: 0x00006590 File Offset: 0x00004790
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe CreateEnvironmentVariableInput()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EnvironmentVariableService.CreateEnvironmentVariableInput>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnvironmentVariableService.CreateEnvironmentVariableInput.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600013C RID: 316 RVA: 0x000065DC File Offset: 0x000047DC
			// Note: this type is marked as 'beforefieldinit'.
			static CreateEnvironmentVariableInput()
			{
				Il2CppClassPointerStore<EnvironmentVariableService.CreateEnvironmentVariableInput>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EnvironmentVariableService>.NativeClassPtr, "CreateEnvironmentVariableInput");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EnvironmentVariableService.CreateEnvironmentVariableInput>.NativeClassPtr);
				EnvironmentVariableService.CreateEnvironmentVariableInput.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnvironmentVariableService.CreateEnvironmentVariableInput>.NativeClassPtr, "name");
				EnvironmentVariableService.CreateEnvironmentVariableInput.NativeFieldInfoPtr_value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnvironmentVariableService.CreateEnvironmentVariableInput>.NativeClassPtr, "value");
				EnvironmentVariableService.CreateEnvironmentVariableInput.NativeFieldInfoPtr_organization = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnvironmentVariableService.CreateEnvironmentVariableInput>.NativeClassPtr, "organization");
				EnvironmentVariableService.CreateEnvironmentVariableInput.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnvironmentVariableService.CreateEnvironmentVariableInput>.NativeClassPtr, 100663351);
			}

			// Token: 0x0600013D RID: 317 RVA: 0x000025B8 File Offset: 0x000007B8
			public CreateEnvironmentVariableInput(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000065 RID: 101
			// (get) Token: 0x0600013E RID: 318 RVA: 0x00006658 File Offset: 0x00004858
			// (set) Token: 0x0600013F RID: 319 RVA: 0x00006681 File Offset: 0x00004881
			public unsafe string name
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnvironmentVariableService.CreateEnvironmentVariableInput.NativeFieldInfoPtr_name);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnvironmentVariableService.CreateEnvironmentVariableInput.NativeFieldInfoPtr_name), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000066 RID: 102
			// (get) Token: 0x06000140 RID: 320 RVA: 0x000066A8 File Offset: 0x000048A8
			// (set) Token: 0x06000141 RID: 321 RVA: 0x000066D1 File Offset: 0x000048D1
			public unsafe string value
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnvironmentVariableService.CreateEnvironmentVariableInput.NativeFieldInfoPtr_value);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnvironmentVariableService.CreateEnvironmentVariableInput.NativeFieldInfoPtr_value), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000067 RID: 103
			// (get) Token: 0x06000142 RID: 322 RVA: 0x000066F8 File Offset: 0x000048F8
			// (set) Token: 0x06000143 RID: 323 RVA: 0x00006721 File Offset: 0x00004921
			public unsafe string organization
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnvironmentVariableService.CreateEnvironmentVariableInput.NativeFieldInfoPtr_organization);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnvironmentVariableService.CreateEnvironmentVariableInput.NativeFieldInfoPtr_organization), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x040000C1 RID: 193
			private static readonly IntPtr NativeFieldInfoPtr_name;

			// Token: 0x040000C2 RID: 194
			private static readonly IntPtr NativeFieldInfoPtr_value;

			// Token: 0x040000C3 RID: 195
			private static readonly IntPtr NativeFieldInfoPtr_organization;

			// Token: 0x040000C4 RID: 196
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000025 RID: 37
		public sealed class DeleteEnvironmentVariableInput : Object
		{
			// Token: 0x06000144 RID: 324 RVA: 0x00006748 File Offset: 0x00004948
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DeleteEnvironmentVariableInput()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EnvironmentVariableService.DeleteEnvironmentVariableInput>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnvironmentVariableService.DeleteEnvironmentVariableInput.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000145 RID: 325 RVA: 0x00006794 File Offset: 0x00004994
			// Note: this type is marked as 'beforefieldinit'.
			static DeleteEnvironmentVariableInput()
			{
				Il2CppClassPointerStore<EnvironmentVariableService.DeleteEnvironmentVariableInput>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EnvironmentVariableService>.NativeClassPtr, "DeleteEnvironmentVariableInput");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EnvironmentVariableService.DeleteEnvironmentVariableInput>.NativeClassPtr);
				EnvironmentVariableService.DeleteEnvironmentVariableInput.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnvironmentVariableService.DeleteEnvironmentVariableInput>.NativeClassPtr, "name");
				EnvironmentVariableService.DeleteEnvironmentVariableInput.NativeFieldInfoPtr_organization = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnvironmentVariableService.DeleteEnvironmentVariableInput>.NativeClassPtr, "organization");
				EnvironmentVariableService.DeleteEnvironmentVariableInput.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnvironmentVariableService.DeleteEnvironmentVariableInput>.NativeClassPtr, 100663352);
			}

			// Token: 0x06000146 RID: 326 RVA: 0x000025B8 File Offset: 0x000007B8
			public DeleteEnvironmentVariableInput(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000068 RID: 104
			// (get) Token: 0x06000147 RID: 327 RVA: 0x000067FC File Offset: 0x000049FC
			// (set) Token: 0x06000148 RID: 328 RVA: 0x00006825 File Offset: 0x00004A25
			public unsafe string name
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnvironmentVariableService.DeleteEnvironmentVariableInput.NativeFieldInfoPtr_name);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnvironmentVariableService.DeleteEnvironmentVariableInput.NativeFieldInfoPtr_name), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000069 RID: 105
			// (get) Token: 0x06000149 RID: 329 RVA: 0x0000684C File Offset: 0x00004A4C
			// (set) Token: 0x0600014A RID: 330 RVA: 0x00006875 File Offset: 0x00004A75
			public unsafe string organization
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnvironmentVariableService.DeleteEnvironmentVariableInput.NativeFieldInfoPtr_organization);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnvironmentVariableService.DeleteEnvironmentVariableInput.NativeFieldInfoPtr_organization), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x040000C5 RID: 197
			private static readonly IntPtr NativeFieldInfoPtr_name;

			// Token: 0x040000C6 RID: 198
			private static readonly IntPtr NativeFieldInfoPtr_organization;

			// Token: 0x040000C7 RID: 199
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000026 RID: 38
		public sealed class UserWithEnvironmentVariables : Object
		{
			// Token: 0x0600014B RID: 331 RVA: 0x0000689C File Offset: 0x00004A9C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UserWithEnvironmentVariables()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EnvironmentVariableService.UserWithEnvironmentVariables>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnvironmentVariableService.UserWithEnvironmentVariables.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600014C RID: 332 RVA: 0x000068E8 File Offset: 0x00004AE8
			// Note: this type is marked as 'beforefieldinit'.
			static UserWithEnvironmentVariables()
			{
				Il2CppClassPointerStore<EnvironmentVariableService.UserWithEnvironmentVariables>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EnvironmentVariableService>.NativeClassPtr, "UserWithEnvironmentVariables");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EnvironmentVariableService.UserWithEnvironmentVariables>.NativeClassPtr);
				EnvironmentVariableService.UserWithEnvironmentVariables.NativeFieldInfoPtr_environmentVariables = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnvironmentVariableService.UserWithEnvironmentVariables>.NativeClassPtr, "environmentVariables");
				EnvironmentVariableService.UserWithEnvironmentVariables.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnvironmentVariableService.UserWithEnvironmentVariables>.NativeClassPtr, 100663353);
			}

			// Token: 0x0600014D RID: 333 RVA: 0x000025B8 File Offset: 0x000007B8
			public UserWithEnvironmentVariables(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700006A RID: 106
			// (get) Token: 0x0600014E RID: 334 RVA: 0x0000693C File Offset: 0x00004B3C
			// (set) Token: 0x0600014F RID: 335 RVA: 0x00006970 File Offset: 0x00004B70
			public unsafe Il2CppReferenceArray<EnvironmentVariable> environmentVariables
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnvironmentVariableService.UserWithEnvironmentVariables.NativeFieldInfoPtr_environmentVariables);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<EnvironmentVariable>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnvironmentVariableService.UserWithEnvironmentVariables.NativeFieldInfoPtr_environmentVariables), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040000C8 RID: 200
			private static readonly IntPtr NativeFieldInfoPtr_environmentVariables;

			// Token: 0x040000C9 RID: 201
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000027 RID: 39
		[ObfuscatedName("Function.Services.EnvironmentVariableService/<List>d__0")]
		public sealed class _List_d__0 : ValueType
		{
			// Token: 0x06000150 RID: 336 RVA: 0x00006998 File Offset: 0x00004B98
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1140682, XrefRangeEnd = 1140751, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnvironmentVariableService._List_d__0.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000151 RID: 337 RVA: 0x000069E0 File Offset: 0x00004BE0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1140751, XrefRangeEnd = 1140757, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnvironmentVariableService._List_d__0.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000152 RID: 338 RVA: 0x00006A40 File Offset: 0x00004C40
			// Note: this type is marked as 'beforefieldinit'.
			static _List_d__0()
			{
				Il2CppClassPointerStore<EnvironmentVariableService._List_d__0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EnvironmentVariableService>.NativeClassPtr, "<List>d__0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EnvironmentVariableService._List_d__0>.NativeClassPtr);
				EnvironmentVariableService._List_d__0.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnvironmentVariableService._List_d__0>.NativeClassPtr, "<>1__state");
				EnvironmentVariableService._List_d__0.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnvironmentVariableService._List_d__0>.NativeClassPtr, "<>t__builder");
				EnvironmentVariableService._List_d__0.NativeFieldInfoPtr_field_Public_EnvironmentVariableService_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnvironmentVariableService._List_d__0>.NativeClassPtr, "<>4__this");
				EnvironmentVariableService._List_d__0.NativeFieldInfoPtr_organization = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnvironmentVariableService._List_d__0>.NativeClassPtr, "organization");
				EnvironmentVariableService._List_d__0.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnvironmentVariableService._List_d__0>.NativeClassPtr, "<>u__1");
				EnvironmentVariableService._List_d__0.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnvironmentVariableService._List_d__0>.NativeClassPtr, 100663354);
				EnvironmentVariableService._List_d__0.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnvironmentVariableService._List_d__0>.NativeClassPtr, 100663355);
			}

			// Token: 0x06000153 RID: 339 RVA: 0x00002F9B File Offset: 0x0000119B
			public _List_d__0(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000154 RID: 340 RVA: 0x00006AF7 File Offset: 0x00004CF7
			public _List_d__0()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EnvironmentVariableService._List_d__0>.NativeClassPtr))
			{
			}

			// Token: 0x1700006B RID: 107
			// (get) Token: 0x06000155 RID: 341 RVA: 0x00006B0C File Offset: 0x00004D0C
			// (set) Token: 0x06000156 RID: 342 RVA: 0x00006B34 File Offset: 0x00004D34
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnvironmentVariableService._List_d__0.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnvironmentVariableService._List_d__0.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x1700006C RID: 108
			// (get) Token: 0x06000157 RID: 343 RVA: 0x00006B58 File Offset: 0x00004D58
			// (set) Token: 0x06000158 RID: 344 RVA: 0x00006B8C File Offset: 0x00004D8C
			public unsafe AsyncTaskMethodBuilder<Il2CppReferenceArray<EnvironmentVariable>> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnvironmentVariableService._List_d__0.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<Il2CppReferenceArray<EnvironmentVariable>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnvironmentVariableService._List_d__0.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700006D RID: 109
			// (get) Token: 0x06000159 RID: 345 RVA: 0x00006BB4 File Offset: 0x00004DB4
			// (set) Token: 0x0600015A RID: 346 RVA: 0x00006BE8 File Offset: 0x00004DE8
			public unsafe EnvironmentVariableService field_Public_EnvironmentVariableService_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnvironmentVariableService._List_d__0.NativeFieldInfoPtr_field_Public_EnvironmentVariableService_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<EnvironmentVariableService>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnvironmentVariableService._List_d__0.NativeFieldInfoPtr_field_Public_EnvironmentVariableService_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700006E RID: 110
			// (get) Token: 0x0600015B RID: 347 RVA: 0x00006C10 File Offset: 0x00004E10
			// (set) Token: 0x0600015C RID: 348 RVA: 0x00006C39 File Offset: 0x00004E39
			public unsafe string organization
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnvironmentVariableService._List_d__0.NativeFieldInfoPtr_organization);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnvironmentVariableService._List_d__0.NativeFieldInfoPtr_organization), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x1700006F RID: 111
			// (get) Token: 0x0600015D RID: 349 RVA: 0x00006C60 File Offset: 0x00004E60
			// (set) Token: 0x0600015E RID: 350 RVA: 0x00006C94 File Offset: 0x00004E94
			public unsafe TaskAwaiter<EnvironmentVariableService.UserWithEnvironmentVariables> __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnvironmentVariableService._List_d__0.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<EnvironmentVariableService.UserWithEnvironmentVariables>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnvironmentVariableService._List_d__0.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040000CA RID: 202
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x040000CB RID: 203
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x040000CC RID: 204
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_EnvironmentVariableService_0;

			// Token: 0x040000CD RID: 205
			private static readonly IntPtr NativeFieldInfoPtr_organization;

			// Token: 0x040000CE RID: 206
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x040000CF RID: 207
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x040000D0 RID: 208
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}
	}
}
