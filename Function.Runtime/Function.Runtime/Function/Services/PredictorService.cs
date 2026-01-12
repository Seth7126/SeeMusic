using System;
using Function.Graph;
using Function.Types;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Threading.Tasks;

namespace Function.Services
{
	// Token: 0x02000034 RID: 52
	public sealed class PredictorService : Object
	{
		// Token: 0x0600020E RID: 526 RVA: 0x00009500 File Offset: 0x00007700
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1142222, XrefRangeEnd = 1142252, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<Predictor> Retrieve(string tag)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(tag);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredictorService.NativeMethodInfoPtr_Retrieve_Public_Task_1_Predictor_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Predictor>>(intPtr3) : null;
			}
		}

		// Token: 0x0600020F RID: 527 RVA: 0x00009570 File Offset: 0x00007770
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1142252, XrefRangeEnd = 1142267, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<Il2CppReferenceArray<Predictor>> List(string owner = null, Nullable<PredictorStatus> status = null, Nullable<int> offset = null, Nullable<int> count = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(owner);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(status);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(offset);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(count);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredictorService.NativeMethodInfoPtr_List_Public_Task_1_Il2CppReferenceArray_1_Predictor_String_Nullable_1_PredictorStatus_Nullable_1_Int32_Nullable_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Il2CppReferenceArray<Predictor>>>(intPtr3) : null;
		}

		// Token: 0x06000210 RID: 528 RVA: 0x00009628 File Offset: 0x00007828
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1142267, XrefRangeEnd = 1142298, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<Il2CppReferenceArray<Predictor>> Search(string query = null, Nullable<int> offset = null, Nullable<int> count = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(query);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(offset);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(count);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredictorService.NativeMethodInfoPtr_Search_Public_Task_1_Il2CppReferenceArray_1_Predictor_String_Nullable_1_Int32_Nullable_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Il2CppReferenceArray<Predictor>>>(intPtr3) : null;
		}

		// Token: 0x06000211 RID: 529 RVA: 0x000096C8 File Offset: 0x000078C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1142298, XrefRangeEnd = 1142356, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<Predictor> Create(string tag, string notebook, Nullable<PredictorType> type = null, Nullable<AccessMode> access = null, string description = null, string media = null, Nullable<Acceleration> acceleration = null, Dictionary<string, string> environment = null, string license = null, Nullable<bool> overwrite = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(tag);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(notebook);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(access);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(description);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(media);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(acceleration);
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(environment);
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(license);
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(overwrite);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredictorService.NativeMethodInfoPtr_Create_Public_Task_1_Predictor_String_String_Nullable_1_PredictorType_Nullable_1_AccessMode_String_String_Nullable_1_Acceleration_Dictionary_2_String_String_String_Nullable_1_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Predictor>>(intPtr3) : null;
		}

		// Token: 0x06000212 RID: 530 RVA: 0x00009810 File Offset: 0x00007A10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1142356, XrefRangeEnd = 1142379, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<bool> Delete(string tag)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(tag);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredictorService.NativeMethodInfoPtr_Delete_Public_Task_1_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<bool>>(intPtr3) : null;
			}
		}

		// Token: 0x06000213 RID: 531 RVA: 0x00009880 File Offset: 0x00007A80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1142379, XrefRangeEnd = 1142409, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<Predictor> Archive(string tag)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(tag);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredictorService.NativeMethodInfoPtr_Archive_Public_Task_1_Predictor_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Predictor>>(intPtr3) : null;
			}
		}

		// Token: 0x06000214 RID: 532 RVA: 0x000098F0 File Offset: 0x00007AF0
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PredictorService(IGraphClient client)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PredictorService>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(client);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredictorService.NativeMethodInfoPtr__ctor_Internal_Void_IGraphClient_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000215 RID: 533 RVA: 0x00009954 File Offset: 0x00007B54
		// Note: this type is marked as 'beforefieldinit'.
		static PredictorService()
		{
			Il2CppClassPointerStore<PredictorService>.NativeClassPtr = IL2CPP.GetIl2CppClass("Function.Runtime.dll", "Function.Services", "PredictorService");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PredictorService>.NativeClassPtr);
			PredictorService.NativeFieldInfoPtr_client = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictorService>.NativeClassPtr, "client");
			PredictorService.NativeFieldInfoPtr_Fields = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictorService>.NativeClassPtr, "Fields");
			PredictorService.NativeMethodInfoPtr_Retrieve_Public_Task_1_Predictor_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredictorService>.NativeClassPtr, 100663379);
			PredictorService.NativeMethodInfoPtr_List_Public_Task_1_Il2CppReferenceArray_1_Predictor_String_Nullable_1_PredictorStatus_Nullable_1_Int32_Nullable_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredictorService>.NativeClassPtr, 100663380);
			PredictorService.NativeMethodInfoPtr_Search_Public_Task_1_Il2CppReferenceArray_1_Predictor_String_Nullable_1_Int32_Nullable_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredictorService>.NativeClassPtr, 100663381);
			PredictorService.NativeMethodInfoPtr_Create_Public_Task_1_Predictor_String_String_Nullable_1_PredictorType_Nullable_1_AccessMode_String_String_Nullable_1_Acceleration_Dictionary_2_String_String_String_Nullable_1_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredictorService>.NativeClassPtr, 100663382);
			PredictorService.NativeMethodInfoPtr_Delete_Public_Task_1_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredictorService>.NativeClassPtr, 100663383);
			PredictorService.NativeMethodInfoPtr_Archive_Public_Task_1_Predictor_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredictorService>.NativeClassPtr, 100663384);
			PredictorService.NativeMethodInfoPtr__ctor_Internal_Void_IGraphClient_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredictorService>.NativeClassPtr, 100663385);
		}

		// Token: 0x06000216 RID: 534 RVA: 0x000025B8 File Offset: 0x000007B8
		public PredictorService(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x06000217 RID: 535 RVA: 0x00009A38 File Offset: 0x00007C38
		// (set) Token: 0x06000218 RID: 536 RVA: 0x00009A6C File Offset: 0x00007C6C
		public unsafe IGraphClient client
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorService.NativeFieldInfoPtr_client);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IGraphClient>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorService.NativeFieldInfoPtr_client), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x06000219 RID: 537 RVA: 0x00009A94 File Offset: 0x00007C94
		// (set) Token: 0x0600021A RID: 538 RVA: 0x00009AB4 File Offset: 0x00007CB4
		public unsafe static string Fields
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(PredictorService.NativeFieldInfoPtr_Fields, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PredictorService.NativeFieldInfoPtr_Fields, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x0400012A RID: 298
		private static readonly IntPtr NativeFieldInfoPtr_client;

		// Token: 0x0400012B RID: 299
		private static readonly IntPtr NativeFieldInfoPtr_Fields;

		// Token: 0x0400012C RID: 300
		private static readonly IntPtr NativeMethodInfoPtr_Retrieve_Public_Task_1_Predictor_String_0;

		// Token: 0x0400012D RID: 301
		private static readonly IntPtr NativeMethodInfoPtr_List_Public_Task_1_Il2CppReferenceArray_1_Predictor_String_Nullable_1_PredictorStatus_Nullable_1_Int32_Nullable_1_Int32_0;

		// Token: 0x0400012E RID: 302
		private static readonly IntPtr NativeMethodInfoPtr_Search_Public_Task_1_Il2CppReferenceArray_1_Predictor_String_Nullable_1_Int32_Nullable_1_Int32_0;

		// Token: 0x0400012F RID: 303
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Task_1_Predictor_String_String_Nullable_1_PredictorType_Nullable_1_AccessMode_String_String_Nullable_1_Acceleration_Dictionary_2_String_String_String_Nullable_1_Boolean_0;

		// Token: 0x04000130 RID: 304
		private static readonly IntPtr NativeMethodInfoPtr_Delete_Public_Task_1_Boolean_String_0;

		// Token: 0x04000131 RID: 305
		private static readonly IntPtr NativeMethodInfoPtr_Archive_Public_Task_1_Predictor_String_0;

		// Token: 0x04000132 RID: 306
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_IGraphClient_0;

		// Token: 0x02000035 RID: 53
		public sealed class PredictorInput : Object
		{
			// Token: 0x0600021B RID: 539 RVA: 0x00009ACC File Offset: 0x00007CCC
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe PredictorInput()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PredictorService.PredictorInput>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredictorService.PredictorInput.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600021C RID: 540 RVA: 0x00009B18 File Offset: 0x00007D18
			// Note: this type is marked as 'beforefieldinit'.
			static PredictorInput()
			{
				Il2CppClassPointerStore<PredictorService.PredictorInput>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PredictorService>.NativeClassPtr, "PredictorInput");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PredictorService.PredictorInput>.NativeClassPtr);
				PredictorService.PredictorInput.NativeFieldInfoPtr_tag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictorService.PredictorInput>.NativeClassPtr, "tag");
				PredictorService.PredictorInput.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredictorService.PredictorInput>.NativeClassPtr, 100663387);
			}

			// Token: 0x0600021D RID: 541 RVA: 0x000025B8 File Offset: 0x000007B8
			public PredictorInput(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000B1 RID: 177
			// (get) Token: 0x0600021E RID: 542 RVA: 0x00009B6C File Offset: 0x00007D6C
			// (set) Token: 0x0600021F RID: 543 RVA: 0x00009B95 File Offset: 0x00007D95
			public unsafe string tag
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorService.PredictorInput.NativeFieldInfoPtr_tag);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorService.PredictorInput.NativeFieldInfoPtr_tag), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x04000133 RID: 307
			private static readonly IntPtr NativeFieldInfoPtr_tag;

			// Token: 0x04000134 RID: 308
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000036 RID: 54
		public sealed class PredictorsInput : Object
		{
			// Token: 0x06000220 RID: 544 RVA: 0x00009BBC File Offset: 0x00007DBC
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe PredictorsInput()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PredictorService.PredictorsInput>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredictorService.PredictorsInput.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000221 RID: 545 RVA: 0x00009C08 File Offset: 0x00007E08
			// Note: this type is marked as 'beforefieldinit'.
			static PredictorsInput()
			{
				Il2CppClassPointerStore<PredictorService.PredictorsInput>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PredictorService>.NativeClassPtr, "PredictorsInput");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PredictorService.PredictorsInput>.NativeClassPtr);
				PredictorService.PredictorsInput.NativeFieldInfoPtr_query = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictorService.PredictorsInput>.NativeClassPtr, "query");
				PredictorService.PredictorsInput.NativeFieldInfoPtr_offset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictorService.PredictorsInput>.NativeClassPtr, "offset");
				PredictorService.PredictorsInput.NativeFieldInfoPtr_count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictorService.PredictorsInput>.NativeClassPtr, "count");
				PredictorService.PredictorsInput.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredictorService.PredictorsInput>.NativeClassPtr, 100663388);
			}

			// Token: 0x06000222 RID: 546 RVA: 0x000025B8 File Offset: 0x000007B8
			public PredictorsInput(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000B2 RID: 178
			// (get) Token: 0x06000223 RID: 547 RVA: 0x00009C84 File Offset: 0x00007E84
			// (set) Token: 0x06000224 RID: 548 RVA: 0x00009CAD File Offset: 0x00007EAD
			public unsafe string query
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorService.PredictorsInput.NativeFieldInfoPtr_query);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorService.PredictorsInput.NativeFieldInfoPtr_query), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170000B3 RID: 179
			// (get) Token: 0x06000225 RID: 549 RVA: 0x00009CD4 File Offset: 0x00007ED4
			// (set) Token: 0x06000226 RID: 550 RVA: 0x00009D08 File Offset: 0x00007F08
			public unsafe Nullable<int> offset
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorService.PredictorsInput.NativeFieldInfoPtr_offset);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Nullable<int>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorService.PredictorsInput.NativeFieldInfoPtr_offset), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000B4 RID: 180
			// (get) Token: 0x06000227 RID: 551 RVA: 0x00009D30 File Offset: 0x00007F30
			// (set) Token: 0x06000228 RID: 552 RVA: 0x00009D64 File Offset: 0x00007F64
			public unsafe Nullable<int> count
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorService.PredictorsInput.NativeFieldInfoPtr_count);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Nullable<int>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorService.PredictorsInput.NativeFieldInfoPtr_count), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000135 RID: 309
			private static readonly IntPtr NativeFieldInfoPtr_query;

			// Token: 0x04000136 RID: 310
			private static readonly IntPtr NativeFieldInfoPtr_offset;

			// Token: 0x04000137 RID: 311
			private static readonly IntPtr NativeFieldInfoPtr_count;

			// Token: 0x04000138 RID: 312
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000037 RID: 55
		public sealed class UserPredictorsInput : Object
		{
			// Token: 0x06000229 RID: 553 RVA: 0x00009D8C File Offset: 0x00007F8C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UserPredictorsInput()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PredictorService.UserPredictorsInput>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredictorService.UserPredictorsInput.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600022A RID: 554 RVA: 0x00009DD8 File Offset: 0x00007FD8
			// Note: this type is marked as 'beforefieldinit'.
			static UserPredictorsInput()
			{
				Il2CppClassPointerStore<PredictorService.UserPredictorsInput>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PredictorService>.NativeClassPtr, "UserPredictorsInput");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PredictorService.UserPredictorsInput>.NativeClassPtr);
				PredictorService.UserPredictorsInput.NativeFieldInfoPtr_status = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictorService.UserPredictorsInput>.NativeClassPtr, "status");
				PredictorService.UserPredictorsInput.NativeFieldInfoPtr_offset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictorService.UserPredictorsInput>.NativeClassPtr, "offset");
				PredictorService.UserPredictorsInput.NativeFieldInfoPtr_count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictorService.UserPredictorsInput>.NativeClassPtr, "count");
				PredictorService.UserPredictorsInput.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredictorService.UserPredictorsInput>.NativeClassPtr, 100663389);
			}

			// Token: 0x0600022B RID: 555 RVA: 0x000025B8 File Offset: 0x000007B8
			public UserPredictorsInput(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000B5 RID: 181
			// (get) Token: 0x0600022C RID: 556 RVA: 0x00009E54 File Offset: 0x00008054
			// (set) Token: 0x0600022D RID: 557 RVA: 0x00009E88 File Offset: 0x00008088
			public unsafe Nullable<PredictorStatus> status
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorService.UserPredictorsInput.NativeFieldInfoPtr_status);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Nullable<PredictorStatus>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorService.UserPredictorsInput.NativeFieldInfoPtr_status), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000B6 RID: 182
			// (get) Token: 0x0600022E RID: 558 RVA: 0x00009EB0 File Offset: 0x000080B0
			// (set) Token: 0x0600022F RID: 559 RVA: 0x00009EE4 File Offset: 0x000080E4
			public unsafe Nullable<int> offset
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorService.UserPredictorsInput.NativeFieldInfoPtr_offset);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Nullable<int>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorService.UserPredictorsInput.NativeFieldInfoPtr_offset), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000B7 RID: 183
			// (get) Token: 0x06000230 RID: 560 RVA: 0x00009F0C File Offset: 0x0000810C
			// (set) Token: 0x06000231 RID: 561 RVA: 0x00009F40 File Offset: 0x00008140
			public unsafe Nullable<int> count
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorService.UserPredictorsInput.NativeFieldInfoPtr_count);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Nullable<int>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorService.UserPredictorsInput.NativeFieldInfoPtr_count), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000139 RID: 313
			private static readonly IntPtr NativeFieldInfoPtr_status;

			// Token: 0x0400013A RID: 314
			private static readonly IntPtr NativeFieldInfoPtr_offset;

			// Token: 0x0400013B RID: 315
			private static readonly IntPtr NativeFieldInfoPtr_count;

			// Token: 0x0400013C RID: 316
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000038 RID: 56
		public sealed class CreatePredictorInput : Object
		{
			// Token: 0x06000232 RID: 562 RVA: 0x00009F68 File Offset: 0x00008168
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe CreatePredictorInput()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PredictorService.CreatePredictorInput>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredictorService.CreatePredictorInput.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000233 RID: 563 RVA: 0x00009FB4 File Offset: 0x000081B4
			// Note: this type is marked as 'beforefieldinit'.
			static CreatePredictorInput()
			{
				Il2CppClassPointerStore<PredictorService.CreatePredictorInput>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PredictorService>.NativeClassPtr, "CreatePredictorInput");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PredictorService.CreatePredictorInput>.NativeClassPtr);
				PredictorService.CreatePredictorInput.NativeFieldInfoPtr_tag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictorService.CreatePredictorInput>.NativeClassPtr, "tag");
				PredictorService.CreatePredictorInput.NativeFieldInfoPtr_notebook = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictorService.CreatePredictorInput>.NativeClassPtr, "notebook");
				PredictorService.CreatePredictorInput.NativeFieldInfoPtr_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictorService.CreatePredictorInput>.NativeClassPtr, "type");
				PredictorService.CreatePredictorInput.NativeFieldInfoPtr_access = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictorService.CreatePredictorInput>.NativeClassPtr, "access");
				PredictorService.CreatePredictorInput.NativeFieldInfoPtr_description = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictorService.CreatePredictorInput>.NativeClassPtr, "description");
				PredictorService.CreatePredictorInput.NativeFieldInfoPtr_media = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictorService.CreatePredictorInput>.NativeClassPtr, "media");
				PredictorService.CreatePredictorInput.NativeFieldInfoPtr_acceleration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictorService.CreatePredictorInput>.NativeClassPtr, "acceleration");
				PredictorService.CreatePredictorInput.NativeFieldInfoPtr_environment = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictorService.CreatePredictorInput>.NativeClassPtr, "environment");
				PredictorService.CreatePredictorInput.NativeFieldInfoPtr_license = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictorService.CreatePredictorInput>.NativeClassPtr, "license");
				PredictorService.CreatePredictorInput.NativeFieldInfoPtr_overwrite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictorService.CreatePredictorInput>.NativeClassPtr, "overwrite");
				PredictorService.CreatePredictorInput.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredictorService.CreatePredictorInput>.NativeClassPtr, 100663390);
			}

			// Token: 0x06000234 RID: 564 RVA: 0x000025B8 File Offset: 0x000007B8
			public CreatePredictorInput(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000B8 RID: 184
			// (get) Token: 0x06000235 RID: 565 RVA: 0x0000A0BC File Offset: 0x000082BC
			// (set) Token: 0x06000236 RID: 566 RVA: 0x0000A0E5 File Offset: 0x000082E5
			public unsafe string tag
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorService.CreatePredictorInput.NativeFieldInfoPtr_tag);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorService.CreatePredictorInput.NativeFieldInfoPtr_tag), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170000B9 RID: 185
			// (get) Token: 0x06000237 RID: 567 RVA: 0x0000A10C File Offset: 0x0000830C
			// (set) Token: 0x06000238 RID: 568 RVA: 0x0000A135 File Offset: 0x00008335
			public unsafe string notebook
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorService.CreatePredictorInput.NativeFieldInfoPtr_notebook);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorService.CreatePredictorInput.NativeFieldInfoPtr_notebook), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170000BA RID: 186
			// (get) Token: 0x06000239 RID: 569 RVA: 0x0000A15C File Offset: 0x0000835C
			// (set) Token: 0x0600023A RID: 570 RVA: 0x0000A190 File Offset: 0x00008390
			public unsafe Nullable<PredictorType> type
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorService.CreatePredictorInput.NativeFieldInfoPtr_type);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Nullable<PredictorType>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorService.CreatePredictorInput.NativeFieldInfoPtr_type), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000BB RID: 187
			// (get) Token: 0x0600023B RID: 571 RVA: 0x0000A1B8 File Offset: 0x000083B8
			// (set) Token: 0x0600023C RID: 572 RVA: 0x0000A1EC File Offset: 0x000083EC
			public unsafe Nullable<AccessMode> access
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorService.CreatePredictorInput.NativeFieldInfoPtr_access);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Nullable<AccessMode>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorService.CreatePredictorInput.NativeFieldInfoPtr_access), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000BC RID: 188
			// (get) Token: 0x0600023D RID: 573 RVA: 0x0000A214 File Offset: 0x00008414
			// (set) Token: 0x0600023E RID: 574 RVA: 0x0000A23D File Offset: 0x0000843D
			public unsafe string description
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorService.CreatePredictorInput.NativeFieldInfoPtr_description);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorService.CreatePredictorInput.NativeFieldInfoPtr_description), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170000BD RID: 189
			// (get) Token: 0x0600023F RID: 575 RVA: 0x0000A264 File Offset: 0x00008464
			// (set) Token: 0x06000240 RID: 576 RVA: 0x0000A28D File Offset: 0x0000848D
			public unsafe string media
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorService.CreatePredictorInput.NativeFieldInfoPtr_media);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorService.CreatePredictorInput.NativeFieldInfoPtr_media), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170000BE RID: 190
			// (get) Token: 0x06000241 RID: 577 RVA: 0x0000A2B4 File Offset: 0x000084B4
			// (set) Token: 0x06000242 RID: 578 RVA: 0x0000A2E8 File Offset: 0x000084E8
			public unsafe Nullable<Acceleration> acceleration
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorService.CreatePredictorInput.NativeFieldInfoPtr_acceleration);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Nullable<Acceleration>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorService.CreatePredictorInput.NativeFieldInfoPtr_acceleration), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000BF RID: 191
			// (get) Token: 0x06000243 RID: 579 RVA: 0x0000A310 File Offset: 0x00008510
			// (set) Token: 0x06000244 RID: 580 RVA: 0x0000A344 File Offset: 0x00008544
			public unsafe Il2CppReferenceArray<PredictorService.EnvironmentVariableInput> environment
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorService.CreatePredictorInput.NativeFieldInfoPtr_environment);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<PredictorService.EnvironmentVariableInput>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorService.CreatePredictorInput.NativeFieldInfoPtr_environment), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000C0 RID: 192
			// (get) Token: 0x06000245 RID: 581 RVA: 0x0000A36C File Offset: 0x0000856C
			// (set) Token: 0x06000246 RID: 582 RVA: 0x0000A395 File Offset: 0x00008595
			public unsafe string license
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorService.CreatePredictorInput.NativeFieldInfoPtr_license);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorService.CreatePredictorInput.NativeFieldInfoPtr_license), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170000C1 RID: 193
			// (get) Token: 0x06000247 RID: 583 RVA: 0x0000A3BC File Offset: 0x000085BC
			// (set) Token: 0x06000248 RID: 584 RVA: 0x0000A3F0 File Offset: 0x000085F0
			public unsafe Nullable<bool> overwrite
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorService.CreatePredictorInput.NativeFieldInfoPtr_overwrite);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Nullable<bool>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorService.CreatePredictorInput.NativeFieldInfoPtr_overwrite), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400013D RID: 317
			private static readonly IntPtr NativeFieldInfoPtr_tag;

			// Token: 0x0400013E RID: 318
			private static readonly IntPtr NativeFieldInfoPtr_notebook;

			// Token: 0x0400013F RID: 319
			private static readonly IntPtr NativeFieldInfoPtr_type;

			// Token: 0x04000140 RID: 320
			private static readonly IntPtr NativeFieldInfoPtr_access;

			// Token: 0x04000141 RID: 321
			private static readonly IntPtr NativeFieldInfoPtr_description;

			// Token: 0x04000142 RID: 322
			private static readonly IntPtr NativeFieldInfoPtr_media;

			// Token: 0x04000143 RID: 323
			private static readonly IntPtr NativeFieldInfoPtr_acceleration;

			// Token: 0x04000144 RID: 324
			private static readonly IntPtr NativeFieldInfoPtr_environment;

			// Token: 0x04000145 RID: 325
			private static readonly IntPtr NativeFieldInfoPtr_license;

			// Token: 0x04000146 RID: 326
			private static readonly IntPtr NativeFieldInfoPtr_overwrite;

			// Token: 0x04000147 RID: 327
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000039 RID: 57
		public sealed class DeletePredictorInput : Object
		{
			// Token: 0x06000249 RID: 585 RVA: 0x0000A418 File Offset: 0x00008618
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DeletePredictorInput()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PredictorService.DeletePredictorInput>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredictorService.DeletePredictorInput.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600024A RID: 586 RVA: 0x0000A464 File Offset: 0x00008664
			// Note: this type is marked as 'beforefieldinit'.
			static DeletePredictorInput()
			{
				Il2CppClassPointerStore<PredictorService.DeletePredictorInput>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PredictorService>.NativeClassPtr, "DeletePredictorInput");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PredictorService.DeletePredictorInput>.NativeClassPtr);
				PredictorService.DeletePredictorInput.NativeFieldInfoPtr_tag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictorService.DeletePredictorInput>.NativeClassPtr, "tag");
				PredictorService.DeletePredictorInput.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredictorService.DeletePredictorInput>.NativeClassPtr, 100663391);
			}

			// Token: 0x0600024B RID: 587 RVA: 0x000025B8 File Offset: 0x000007B8
			public DeletePredictorInput(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000C2 RID: 194
			// (get) Token: 0x0600024C RID: 588 RVA: 0x0000A4B8 File Offset: 0x000086B8
			// (set) Token: 0x0600024D RID: 589 RVA: 0x0000A4E1 File Offset: 0x000086E1
			public unsafe string tag
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorService.DeletePredictorInput.NativeFieldInfoPtr_tag);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorService.DeletePredictorInput.NativeFieldInfoPtr_tag), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x04000148 RID: 328
			private static readonly IntPtr NativeFieldInfoPtr_tag;

			// Token: 0x04000149 RID: 329
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200003A RID: 58
		public sealed class ArchivePredictorInput : Object
		{
			// Token: 0x0600024E RID: 590 RVA: 0x0000A508 File Offset: 0x00008708
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ArchivePredictorInput()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PredictorService.ArchivePredictorInput>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredictorService.ArchivePredictorInput.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600024F RID: 591 RVA: 0x0000A554 File Offset: 0x00008754
			// Note: this type is marked as 'beforefieldinit'.
			static ArchivePredictorInput()
			{
				Il2CppClassPointerStore<PredictorService.ArchivePredictorInput>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PredictorService>.NativeClassPtr, "ArchivePredictorInput");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PredictorService.ArchivePredictorInput>.NativeClassPtr);
				PredictorService.ArchivePredictorInput.NativeFieldInfoPtr_tag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictorService.ArchivePredictorInput>.NativeClassPtr, "tag");
				PredictorService.ArchivePredictorInput.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredictorService.ArchivePredictorInput>.NativeClassPtr, 100663392);
			}

			// Token: 0x06000250 RID: 592 RVA: 0x000025B8 File Offset: 0x000007B8
			public ArchivePredictorInput(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000C3 RID: 195
			// (get) Token: 0x06000251 RID: 593 RVA: 0x0000A5A8 File Offset: 0x000087A8
			// (set) Token: 0x06000252 RID: 594 RVA: 0x0000A5D1 File Offset: 0x000087D1
			public unsafe string tag
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorService.ArchivePredictorInput.NativeFieldInfoPtr_tag);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorService.ArchivePredictorInput.NativeFieldInfoPtr_tag), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x0400014A RID: 330
			private static readonly IntPtr NativeFieldInfoPtr_tag;

			// Token: 0x0400014B RID: 331
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200003B RID: 59
		public sealed class EnvironmentVariableInput : Object
		{
			// Token: 0x06000253 RID: 595 RVA: 0x0000A5F8 File Offset: 0x000087F8
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe EnvironmentVariableInput()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PredictorService.EnvironmentVariableInput>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredictorService.EnvironmentVariableInput.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000254 RID: 596 RVA: 0x0000A644 File Offset: 0x00008844
			// Note: this type is marked as 'beforefieldinit'.
			static EnvironmentVariableInput()
			{
				Il2CppClassPointerStore<PredictorService.EnvironmentVariableInput>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PredictorService>.NativeClassPtr, "EnvironmentVariableInput");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PredictorService.EnvironmentVariableInput>.NativeClassPtr);
				PredictorService.EnvironmentVariableInput.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictorService.EnvironmentVariableInput>.NativeClassPtr, "name");
				PredictorService.EnvironmentVariableInput.NativeFieldInfoPtr_value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictorService.EnvironmentVariableInput>.NativeClassPtr, "value");
				PredictorService.EnvironmentVariableInput.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredictorService.EnvironmentVariableInput>.NativeClassPtr, 100663393);
			}

			// Token: 0x06000255 RID: 597 RVA: 0x000025B8 File Offset: 0x000007B8
			public EnvironmentVariableInput(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000C4 RID: 196
			// (get) Token: 0x06000256 RID: 598 RVA: 0x0000A6AC File Offset: 0x000088AC
			// (set) Token: 0x06000257 RID: 599 RVA: 0x0000A6D5 File Offset: 0x000088D5
			public unsafe string name
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorService.EnvironmentVariableInput.NativeFieldInfoPtr_name);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorService.EnvironmentVariableInput.NativeFieldInfoPtr_name), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170000C5 RID: 197
			// (get) Token: 0x06000258 RID: 600 RVA: 0x0000A6FC File Offset: 0x000088FC
			// (set) Token: 0x06000259 RID: 601 RVA: 0x0000A725 File Offset: 0x00008925
			public unsafe string value
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorService.EnvironmentVariableInput.NativeFieldInfoPtr_value);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorService.EnvironmentVariableInput.NativeFieldInfoPtr_value), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x0400014C RID: 332
			private static readonly IntPtr NativeFieldInfoPtr_name;

			// Token: 0x0400014D RID: 333
			private static readonly IntPtr NativeFieldInfoPtr_value;

			// Token: 0x0400014E RID: 334
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200003C RID: 60
		public sealed class UserWithPredictors : Object
		{
			// Token: 0x0600025A RID: 602 RVA: 0x0000A74C File Offset: 0x0000894C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UserWithPredictors()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PredictorService.UserWithPredictors>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredictorService.UserWithPredictors.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600025B RID: 603 RVA: 0x0000A798 File Offset: 0x00008998
			// Note: this type is marked as 'beforefieldinit'.
			static UserWithPredictors()
			{
				Il2CppClassPointerStore<PredictorService.UserWithPredictors>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PredictorService>.NativeClassPtr, "UserWithPredictors");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PredictorService.UserWithPredictors>.NativeClassPtr);
				PredictorService.UserWithPredictors.NativeFieldInfoPtr_predictors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictorService.UserWithPredictors>.NativeClassPtr, "predictors");
				PredictorService.UserWithPredictors.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredictorService.UserWithPredictors>.NativeClassPtr, 100663394);
			}

			// Token: 0x0600025C RID: 604 RVA: 0x000025B8 File Offset: 0x000007B8
			public UserWithPredictors(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000C6 RID: 198
			// (get) Token: 0x0600025D RID: 605 RVA: 0x0000A7EC File Offset: 0x000089EC
			// (set) Token: 0x0600025E RID: 606 RVA: 0x0000A820 File Offset: 0x00008A20
			public unsafe Il2CppReferenceArray<Predictor> predictors
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorService.UserWithPredictors.NativeFieldInfoPtr_predictors);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Predictor>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorService.UserWithPredictors.NativeFieldInfoPtr_predictors), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400014F RID: 335
			private static readonly IntPtr NativeFieldInfoPtr_predictors;

			// Token: 0x04000150 RID: 336
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200003D RID: 61
		[ObfuscatedName("Function.Services.PredictorService/<List>d__1")]
		public sealed class _List_d__1 : ValueType
		{
			// Token: 0x0600025F RID: 607 RVA: 0x0000A848 File Offset: 0x00008A48
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1142152, XrefRangeEnd = 1142208, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredictorService._List_d__1.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000260 RID: 608 RVA: 0x0000A890 File Offset: 0x00008A90
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1142208, XrefRangeEnd = 1142214, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredictorService._List_d__1.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000261 RID: 609 RVA: 0x0000A8F0 File Offset: 0x00008AF0
			// Note: this type is marked as 'beforefieldinit'.
			static _List_d__1()
			{
				Il2CppClassPointerStore<PredictorService._List_d__1>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PredictorService>.NativeClassPtr, "<List>d__1");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PredictorService._List_d__1>.NativeClassPtr);
				PredictorService._List_d__1.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictorService._List_d__1>.NativeClassPtr, "<>1__state");
				PredictorService._List_d__1.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictorService._List_d__1>.NativeClassPtr, "<>t__builder");
				PredictorService._List_d__1.NativeFieldInfoPtr_field_Public_PredictorService_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictorService._List_d__1>.NativeClassPtr, "<>4__this");
				PredictorService._List_d__1.NativeFieldInfoPtr_owner = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictorService._List_d__1>.NativeClassPtr, "owner");
				PredictorService._List_d__1.NativeFieldInfoPtr_status = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictorService._List_d__1>.NativeClassPtr, "status");
				PredictorService._List_d__1.NativeFieldInfoPtr_offset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictorService._List_d__1>.NativeClassPtr, "offset");
				PredictorService._List_d__1.NativeFieldInfoPtr_count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictorService._List_d__1>.NativeClassPtr, "count");
				PredictorService._List_d__1.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictorService._List_d__1>.NativeClassPtr, "<>u__1");
				PredictorService._List_d__1.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredictorService._List_d__1>.NativeClassPtr, 100663395);
				PredictorService._List_d__1.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredictorService._List_d__1>.NativeClassPtr, 100663396);
			}

			// Token: 0x06000262 RID: 610 RVA: 0x00002F9B File Offset: 0x0000119B
			public _List_d__1(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000263 RID: 611 RVA: 0x0000A9E3 File Offset: 0x00008BE3
			public _List_d__1()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PredictorService._List_d__1>.NativeClassPtr))
			{
			}

			// Token: 0x170000C7 RID: 199
			// (get) Token: 0x06000264 RID: 612 RVA: 0x0000A9F8 File Offset: 0x00008BF8
			// (set) Token: 0x06000265 RID: 613 RVA: 0x0000AA20 File Offset: 0x00008C20
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorService._List_d__1.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorService._List_d__1.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x170000C8 RID: 200
			// (get) Token: 0x06000266 RID: 614 RVA: 0x0000AA44 File Offset: 0x00008C44
			// (set) Token: 0x06000267 RID: 615 RVA: 0x0000AA78 File Offset: 0x00008C78
			public unsafe AsyncTaskMethodBuilder<Il2CppReferenceArray<Predictor>> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorService._List_d__1.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<Il2CppReferenceArray<Predictor>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorService._List_d__1.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000C9 RID: 201
			// (get) Token: 0x06000268 RID: 616 RVA: 0x0000AAA0 File Offset: 0x00008CA0
			// (set) Token: 0x06000269 RID: 617 RVA: 0x0000AAD4 File Offset: 0x00008CD4
			public unsafe PredictorService field_Public_PredictorService_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorService._List_d__1.NativeFieldInfoPtr_field_Public_PredictorService_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PredictorService>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorService._List_d__1.NativeFieldInfoPtr_field_Public_PredictorService_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000CA RID: 202
			// (get) Token: 0x0600026A RID: 618 RVA: 0x0000AAFC File Offset: 0x00008CFC
			// (set) Token: 0x0600026B RID: 619 RVA: 0x0000AB25 File Offset: 0x00008D25
			public unsafe string owner
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorService._List_d__1.NativeFieldInfoPtr_owner);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorService._List_d__1.NativeFieldInfoPtr_owner), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170000CB RID: 203
			// (get) Token: 0x0600026C RID: 620 RVA: 0x0000AB4C File Offset: 0x00008D4C
			// (set) Token: 0x0600026D RID: 621 RVA: 0x0000AB80 File Offset: 0x00008D80
			public unsafe Nullable<PredictorStatus> status
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorService._List_d__1.NativeFieldInfoPtr_status);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Nullable<PredictorStatus>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorService._List_d__1.NativeFieldInfoPtr_status), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000CC RID: 204
			// (get) Token: 0x0600026E RID: 622 RVA: 0x0000ABA8 File Offset: 0x00008DA8
			// (set) Token: 0x0600026F RID: 623 RVA: 0x0000ABDC File Offset: 0x00008DDC
			public unsafe Nullable<int> offset
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorService._List_d__1.NativeFieldInfoPtr_offset);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Nullable<int>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorService._List_d__1.NativeFieldInfoPtr_offset), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000CD RID: 205
			// (get) Token: 0x06000270 RID: 624 RVA: 0x0000AC04 File Offset: 0x00008E04
			// (set) Token: 0x06000271 RID: 625 RVA: 0x0000AC38 File Offset: 0x00008E38
			public unsafe Nullable<int> count
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorService._List_d__1.NativeFieldInfoPtr_count);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Nullable<int>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorService._List_d__1.NativeFieldInfoPtr_count), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000CE RID: 206
			// (get) Token: 0x06000272 RID: 626 RVA: 0x0000AC60 File Offset: 0x00008E60
			// (set) Token: 0x06000273 RID: 627 RVA: 0x0000AC94 File Offset: 0x00008E94
			public unsafe TaskAwaiter<PredictorService.UserWithPredictors> __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorService._List_d__1.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<PredictorService.UserWithPredictors>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorService._List_d__1.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000151 RID: 337
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x04000152 RID: 338
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04000153 RID: 339
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_PredictorService_0;

			// Token: 0x04000154 RID: 340
			private static readonly IntPtr NativeFieldInfoPtr_owner;

			// Token: 0x04000155 RID: 341
			private static readonly IntPtr NativeFieldInfoPtr_status;

			// Token: 0x04000156 RID: 342
			private static readonly IntPtr NativeFieldInfoPtr_offset;

			// Token: 0x04000157 RID: 343
			private static readonly IntPtr NativeFieldInfoPtr_count;

			// Token: 0x04000158 RID: 344
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04000159 RID: 345
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400015A RID: 346
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x0200003E RID: 62
		[ObfuscatedName("Function.Services.PredictorService/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2EnStUnique : Object
		{
			// Token: 0x06000274 RID: 628 RVA: 0x0000ACBC File Offset: 0x00008EBC
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2EnStUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PredictorService.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2EnStUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredictorService.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2EnStUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000275 RID: 629 RVA: 0x0000AD08 File Offset: 0x00008F08
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1142214, XrefRangeEnd = 1142222, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe PredictorService.EnvironmentVariableInput _Create_b__3_0(KeyValuePair<string, string> pair)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(pair);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredictorService.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2EnStUnique.NativeMethodInfoPtr__Create_b__3_0_Internal_EnvironmentVariableInput_KeyValuePair_2_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<PredictorService.EnvironmentVariableInput>(intPtr3) : null;
				}
			}

			// Token: 0x06000276 RID: 630 RVA: 0x0000AD78 File Offset: 0x00008F78
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2EnStUnique()
			{
				Il2CppClassPointerStore<PredictorService.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2EnStUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PredictorService>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PredictorService.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2EnStUnique>.NativeClassPtr);
				PredictorService.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2EnStUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictorService.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2EnStUnique>.NativeClassPtr, "<>9");
				PredictorService.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2EnStUnique.NativeFieldInfoPtr___9__3_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictorService.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2EnStUnique>.NativeClassPtr, "<>9__3_0");
				PredictorService.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2EnStUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredictorService.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2EnStUnique>.NativeClassPtr, 100663398);
				PredictorService.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2EnStUnique.NativeMethodInfoPtr__Create_b__3_0_Internal_EnvironmentVariableInput_KeyValuePair_2_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredictorService.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2EnStUnique>.NativeClassPtr, 100663399);
			}

			// Token: 0x06000277 RID: 631 RVA: 0x000025B8 File Offset: 0x000007B8
			public ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2EnStUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000CF RID: 207
			// (get) Token: 0x06000278 RID: 632 RVA: 0x0000ADF4 File Offset: 0x00008FF4
			// (set) Token: 0x06000279 RID: 633 RVA: 0x0000AE1F File Offset: 0x0000901F
			public unsafe static PredictorService.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2EnStUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PredictorService.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2EnStUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PredictorService.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2EnStUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PredictorService.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2EnStUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000D0 RID: 208
			// (get) Token: 0x0600027A RID: 634 RVA: 0x0000AE34 File Offset: 0x00009034
			// (set) Token: 0x0600027B RID: 635 RVA: 0x0000AE5F File Offset: 0x0000905F
			public unsafe static Func<KeyValuePair<string, string>, PredictorService.EnvironmentVariableInput> __9__3_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PredictorService.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2EnStUnique.NativeFieldInfoPtr___9__3_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, string>, PredictorService.EnvironmentVariableInput>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PredictorService.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2EnStUnique.NativeFieldInfoPtr___9__3_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400015B RID: 347
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400015C RID: 348
			private static readonly IntPtr NativeFieldInfoPtr___9__3_0;

			// Token: 0x0400015D RID: 349
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400015E RID: 350
			private static readonly IntPtr NativeMethodInfoPtr__Create_b__3_0_Internal_EnvironmentVariableInput_KeyValuePair_2_String_String_0;
		}
	}
}
