using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Threading.Tasks;
using NatML.API.Graph;
using NatML.API.Types;

namespace NatML.API.Services
{
	// Token: 0x02000053 RID: 83
	public sealed class PredictorService : Object
	{
		// Token: 0x060003F5 RID: 1013 RVA: 0x000134C8 File Offset: 0x000116C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1122846, XrefRangeEnd = 1122869, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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

		// Token: 0x060003F6 RID: 1014 RVA: 0x00013538 File Offset: 0x00011738
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1122869, XrefRangeEnd = 1122883, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<Il2CppReferenceArray<Predictor>> List(Nullable<bool> mine = null, Nullable<PredictorStatus> status = null, Nullable<int> offset = null, Nullable<int> count = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(mine));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(status));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(offset));
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(count));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredictorService.NativeMethodInfoPtr_List_Public_Task_1_Il2CppReferenceArray_1_Predictor_Nullable_1_Boolean_Nullable_1_PredictorStatus_Nullable_1_Int32_Nullable_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Il2CppReferenceArray<Predictor>>>(intPtr3) : null;
		}

		// Token: 0x060003F7 RID: 1015 RVA: 0x00013604 File Offset: 0x00011804
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1122883, XrefRangeEnd = 1122907, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<Il2CppReferenceArray<Predictor>> Search(string query, Nullable<int> offset = null, Nullable<int> count = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(query);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(offset));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(count));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredictorService.NativeMethodInfoPtr_Search_Public_Task_1_Il2CppReferenceArray_1_Predictor_String_Nullable_1_Int32_Nullable_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Il2CppReferenceArray<Predictor>>>(intPtr3) : null;
		}

		// Token: 0x060003F8 RID: 1016 RVA: 0x000136AC File Offset: 0x000118AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1122907, XrefRangeEnd = 1122932, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<Predictor> Create(string tag, string description = null, Nullable<AccessMode> access = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(tag);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(description);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(access));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredictorService.NativeMethodInfoPtr_Create_Public_Task_1_Predictor_String_String_Nullable_1_AccessMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Predictor>>(intPtr3) : null;
		}

		// Token: 0x060003F9 RID: 1017 RVA: 0x00013750 File Offset: 0x00011950
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1122932, XrefRangeEnd = 1122963, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<Predictor> Update(string tag, string description = null, Nullable<AccessMode> access = null, string license = null, Il2CppStringArray topics = null, string media = null, Il2CppStringArray labels = null, Normalization normalization = null, Nullable<AspectMode> aspectMode = null, AudioFormat audioFormat = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(tag);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(description);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(access));
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(license);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(topics);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(media);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(labels);
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(normalization);
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(aspectMode));
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(audioFormat);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredictorService.NativeMethodInfoPtr_Update_Public_Task_1_Predictor_String_String_Nullable_1_AccessMode_String_Il2CppStringArray_String_Il2CppStringArray_Normalization_Nullable_1_AspectMode_AudioFormat_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Predictor>>(intPtr3) : null;
		}

		// Token: 0x060003FA RID: 1018 RVA: 0x000138A4 File Offset: 0x00011AA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1122963, XrefRangeEnd = 1122986, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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

		// Token: 0x060003FB RID: 1019 RVA: 0x00013914 File Offset: 0x00011B14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1122986, XrefRangeEnd = 1123009, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<Predictor> Publish(string tag)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(tag);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredictorService.NativeMethodInfoPtr_Publish_Public_Task_1_Predictor_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Predictor>>(intPtr3) : null;
			}
		}

		// Token: 0x060003FC RID: 1020 RVA: 0x00013984 File Offset: 0x00011B84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1123009, XrefRangeEnd = 1123032, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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

		// Token: 0x060003FD RID: 1021 RVA: 0x000139F4 File Offset: 0x00011BF4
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

		// Token: 0x060003FE RID: 1022 RVA: 0x00013A58 File Offset: 0x00011C58
		// Note: this type is marked as 'beforefieldinit'.
		static PredictorService()
		{
			Il2CppClassPointerStore<PredictorService>.NativeClassPtr = IL2CPP.GetIl2CppClass("NatML.Runtime.dll", "NatML.API.Services", "PredictorService");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PredictorService>.NativeClassPtr);
			PredictorService.NativeFieldInfoPtr_client = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictorService>.NativeClassPtr, "client");
			PredictorService.NativeFieldInfoPtr_Fields = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictorService>.NativeClassPtr, "Fields");
			PredictorService.NativeMethodInfoPtr_Retrieve_Public_Task_1_Predictor_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredictorService>.NativeClassPtr, 100663637);
			PredictorService.NativeMethodInfoPtr_List_Public_Task_1_Il2CppReferenceArray_1_Predictor_Nullable_1_Boolean_Nullable_1_PredictorStatus_Nullable_1_Int32_Nullable_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredictorService>.NativeClassPtr, 100663638);
			PredictorService.NativeMethodInfoPtr_Search_Public_Task_1_Il2CppReferenceArray_1_Predictor_String_Nullable_1_Int32_Nullable_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredictorService>.NativeClassPtr, 100663639);
			PredictorService.NativeMethodInfoPtr_Create_Public_Task_1_Predictor_String_String_Nullable_1_AccessMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredictorService>.NativeClassPtr, 100663640);
			PredictorService.NativeMethodInfoPtr_Update_Public_Task_1_Predictor_String_String_Nullable_1_AccessMode_String_Il2CppStringArray_String_Il2CppStringArray_Normalization_Nullable_1_AspectMode_AudioFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredictorService>.NativeClassPtr, 100663641);
			PredictorService.NativeMethodInfoPtr_Delete_Public_Task_1_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredictorService>.NativeClassPtr, 100663642);
			PredictorService.NativeMethodInfoPtr_Publish_Public_Task_1_Predictor_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredictorService>.NativeClassPtr, 100663643);
			PredictorService.NativeMethodInfoPtr_Archive_Public_Task_1_Predictor_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredictorService>.NativeClassPtr, 100663644);
			PredictorService.NativeMethodInfoPtr__ctor_Internal_Void_IGraphClient_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredictorService>.NativeClassPtr, 100663645);
		}

		// Token: 0x060003FF RID: 1023 RVA: 0x00002833 File Offset: 0x00000A33
		public PredictorService(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x06000400 RID: 1024 RVA: 0x00013B64 File Offset: 0x00011D64
		// (set) Token: 0x06000401 RID: 1025 RVA: 0x00013B98 File Offset: 0x00011D98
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

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x06000402 RID: 1026 RVA: 0x00013BC0 File Offset: 0x00011DC0
		// (set) Token: 0x06000403 RID: 1027 RVA: 0x00013BE0 File Offset: 0x00011DE0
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

		// Token: 0x04000287 RID: 647
		private static readonly IntPtr NativeFieldInfoPtr_client;

		// Token: 0x04000288 RID: 648
		private static readonly IntPtr NativeFieldInfoPtr_Fields;

		// Token: 0x04000289 RID: 649
		private static readonly IntPtr NativeMethodInfoPtr_Retrieve_Public_Task_1_Predictor_String_0;

		// Token: 0x0400028A RID: 650
		private static readonly IntPtr NativeMethodInfoPtr_List_Public_Task_1_Il2CppReferenceArray_1_Predictor_Nullable_1_Boolean_Nullable_1_PredictorStatus_Nullable_1_Int32_Nullable_1_Int32_0;

		// Token: 0x0400028B RID: 651
		private static readonly IntPtr NativeMethodInfoPtr_Search_Public_Task_1_Il2CppReferenceArray_1_Predictor_String_Nullable_1_Int32_Nullable_1_Int32_0;

		// Token: 0x0400028C RID: 652
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Task_1_Predictor_String_String_Nullable_1_AccessMode_0;

		// Token: 0x0400028D RID: 653
		private static readonly IntPtr NativeMethodInfoPtr_Update_Public_Task_1_Predictor_String_String_Nullable_1_AccessMode_String_Il2CppStringArray_String_Il2CppStringArray_Normalization_Nullable_1_AspectMode_AudioFormat_0;

		// Token: 0x0400028E RID: 654
		private static readonly IntPtr NativeMethodInfoPtr_Delete_Public_Task_1_Boolean_String_0;

		// Token: 0x0400028F RID: 655
		private static readonly IntPtr NativeMethodInfoPtr_Publish_Public_Task_1_Predictor_String_0;

		// Token: 0x04000290 RID: 656
		private static readonly IntPtr NativeMethodInfoPtr_Archive_Public_Task_1_Predictor_String_0;

		// Token: 0x04000291 RID: 657
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_IGraphClient_0;

		// Token: 0x02000054 RID: 84
		[ObfuscatedName("NatML.API.Services.PredictorService/<List>d__1")]
		public sealed class _List_d__1 : ValueType
		{
			// Token: 0x06000404 RID: 1028 RVA: 0x00013BF8 File Offset: 0x00011DF8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1122801, XrefRangeEnd = 1122840, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredictorService._List_d__1.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000405 RID: 1029 RVA: 0x00013C40 File Offset: 0x00011E40
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1122840, XrefRangeEnd = 1122846, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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

			// Token: 0x06000406 RID: 1030 RVA: 0x00013CA0 File Offset: 0x00011EA0
			// Note: this type is marked as 'beforefieldinit'.
			static _List_d__1()
			{
				Il2CppClassPointerStore<PredictorService._List_d__1>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PredictorService>.NativeClassPtr, "<List>d__1");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PredictorService._List_d__1>.NativeClassPtr);
				PredictorService._List_d__1.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictorService._List_d__1>.NativeClassPtr, "<>1__state");
				PredictorService._List_d__1.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictorService._List_d__1>.NativeClassPtr, "<>t__builder");
				PredictorService._List_d__1.NativeFieldInfoPtr_field_Public_PredictorService_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictorService._List_d__1>.NativeClassPtr, "<>4__this");
				PredictorService._List_d__1.NativeFieldInfoPtr_mine = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictorService._List_d__1>.NativeClassPtr, "mine");
				PredictorService._List_d__1.NativeFieldInfoPtr_status = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictorService._List_d__1>.NativeClassPtr, "status");
				PredictorService._List_d__1.NativeFieldInfoPtr_offset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictorService._List_d__1>.NativeClassPtr, "offset");
				PredictorService._List_d__1.NativeFieldInfoPtr_count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictorService._List_d__1>.NativeClassPtr, "count");
				PredictorService._List_d__1.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictorService._List_d__1>.NativeClassPtr, "<>u__1");
				PredictorService._List_d__1.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredictorService._List_d__1>.NativeClassPtr, 100663646);
				PredictorService._List_d__1.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredictorService._List_d__1>.NativeClassPtr, 100663647);
			}

			// Token: 0x06000407 RID: 1031 RVA: 0x00004243 File Offset: 0x00002443
			public _List_d__1(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000408 RID: 1032 RVA: 0x00013D93 File Offset: 0x00011F93
			public _List_d__1()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PredictorService._List_d__1>.NativeClassPtr))
			{
			}

			// Token: 0x17000130 RID: 304
			// (get) Token: 0x06000409 RID: 1033 RVA: 0x00013DA8 File Offset: 0x00011FA8
			// (set) Token: 0x0600040A RID: 1034 RVA: 0x00013DD0 File Offset: 0x00011FD0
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

			// Token: 0x17000131 RID: 305
			// (get) Token: 0x0600040B RID: 1035 RVA: 0x00013DF4 File Offset: 0x00011FF4
			// (set) Token: 0x0600040C RID: 1036 RVA: 0x00013E28 File Offset: 0x00012028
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

			// Token: 0x17000132 RID: 306
			// (get) Token: 0x0600040D RID: 1037 RVA: 0x00013E50 File Offset: 0x00012050
			// (set) Token: 0x0600040E RID: 1038 RVA: 0x00013E84 File Offset: 0x00012084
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

			// Token: 0x17000133 RID: 307
			// (get) Token: 0x0600040F RID: 1039 RVA: 0x00013EAC File Offset: 0x000120AC
			// (set) Token: 0x06000410 RID: 1040 RVA: 0x00013EDE File Offset: 0x000120DE
			public Nullable<bool> mine
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorService._List_d__1.NativeFieldInfoPtr_mine);
					return new Nullable<bool>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<bool>>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorService._List_d__1.NativeFieldInfoPtr_mine), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<bool>>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000134 RID: 308
			// (get) Token: 0x06000411 RID: 1041 RVA: 0x00013F14 File Offset: 0x00012114
			// (set) Token: 0x06000412 RID: 1042 RVA: 0x00013F46 File Offset: 0x00012146
			public Nullable<PredictorStatus> status
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorService._List_d__1.NativeFieldInfoPtr_status);
					return new Nullable<PredictorStatus>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<PredictorStatus>>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorService._List_d__1.NativeFieldInfoPtr_status), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<PredictorStatus>>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000135 RID: 309
			// (get) Token: 0x06000413 RID: 1043 RVA: 0x00013F7C File Offset: 0x0001217C
			// (set) Token: 0x06000414 RID: 1044 RVA: 0x00013FAE File Offset: 0x000121AE
			public Nullable<int> offset
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorService._List_d__1.NativeFieldInfoPtr_offset);
					return new Nullable<int>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<int>>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorService._List_d__1.NativeFieldInfoPtr_offset), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<int>>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000136 RID: 310
			// (get) Token: 0x06000415 RID: 1045 RVA: 0x00013FE4 File Offset: 0x000121E4
			// (set) Token: 0x06000416 RID: 1046 RVA: 0x00014016 File Offset: 0x00012216
			public Nullable<int> count
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorService._List_d__1.NativeFieldInfoPtr_count);
					return new Nullable<int>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<int>>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorService._List_d__1.NativeFieldInfoPtr_count), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<int>>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000137 RID: 311
			// (get) Token: 0x06000417 RID: 1047 RVA: 0x0001404C File Offset: 0x0001224C
			// (set) Token: 0x06000418 RID: 1048 RVA: 0x00014080 File Offset: 0x00012280
			public unsafe TaskAwaiter<Il2CppReferenceArray<Predictor>> __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorService._List_d__1.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<Il2CppReferenceArray<Predictor>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorService._List_d__1.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000292 RID: 658
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x04000293 RID: 659
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04000294 RID: 660
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_PredictorService_0;

			// Token: 0x04000295 RID: 661
			private static readonly IntPtr NativeFieldInfoPtr_mine;

			// Token: 0x04000296 RID: 662
			private static readonly IntPtr NativeFieldInfoPtr_status;

			// Token: 0x04000297 RID: 663
			private static readonly IntPtr NativeFieldInfoPtr_offset;

			// Token: 0x04000298 RID: 664
			private static readonly IntPtr NativeFieldInfoPtr_count;

			// Token: 0x04000299 RID: 665
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x0400029A RID: 666
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400029B RID: 667
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}
	}
}
