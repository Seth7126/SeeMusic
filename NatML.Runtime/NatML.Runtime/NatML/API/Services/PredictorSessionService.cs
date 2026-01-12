using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Threading.Tasks;
using NatML.API.Graph;
using NatML.API.Types;

namespace NatML.API.Services
{
	// Token: 0x0200005C RID: 92
	public sealed class PredictorSessionService : Object
	{
		// Token: 0x06000454 RID: 1108 RVA: 0x00014CC4 File Offset: 0x00012EC4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1123062, RefRangeEnd = 1123063, XrefRangeStart = 1123032, XrefRangeEnd = 1123062, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<PredictorSession> Create(string tag, GraphFormat format, string secret = null, string device = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(tag);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref format;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(secret);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(device);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredictorSessionService.NativeMethodInfoPtr_Create_Public_Task_1_PredictorSession_String_GraphFormat_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<PredictorSession>>(intPtr3) : null;
		}

		// Token: 0x06000455 RID: 1109 RVA: 0x00014D74 File Offset: 0x00012F74
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PredictorSessionService(IGraphClient client)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PredictorSessionService>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(client);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredictorSessionService.NativeMethodInfoPtr__ctor_Internal_Void_IGraphClient_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000456 RID: 1110 RVA: 0x00014DD8 File Offset: 0x00012FD8
		// Note: this type is marked as 'beforefieldinit'.
		static PredictorSessionService()
		{
			Il2CppClassPointerStore<PredictorSessionService>.NativeClassPtr = IL2CPP.GetIl2CppClass("NatML.Runtime.dll", "NatML.API.Services", "PredictorSessionService");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PredictorSessionService>.NativeClassPtr);
			PredictorSessionService.NativeFieldInfoPtr_client = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictorSessionService>.NativeClassPtr, "client");
			PredictorSessionService.NativeMethodInfoPtr_Create_Public_Task_1_PredictorSession_String_GraphFormat_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredictorSessionService>.NativeClassPtr, 100663655);
			PredictorSessionService.NativeMethodInfoPtr__ctor_Internal_Void_IGraphClient_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredictorSessionService>.NativeClassPtr, 100663656);
		}

		// Token: 0x06000457 RID: 1111 RVA: 0x00002833 File Offset: 0x00000A33
		public PredictorSessionService(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x06000458 RID: 1112 RVA: 0x00014E44 File Offset: 0x00013044
		// (set) Token: 0x06000459 RID: 1113 RVA: 0x00014E78 File Offset: 0x00013078
		public unsafe IGraphClient client
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorSessionService.NativeFieldInfoPtr_client);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IGraphClient>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorSessionService.NativeFieldInfoPtr_client), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040002B6 RID: 694
		private static readonly IntPtr NativeFieldInfoPtr_client;

		// Token: 0x040002B7 RID: 695
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Task_1_PredictorSession_String_GraphFormat_String_String_0;

		// Token: 0x040002B8 RID: 696
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_IGraphClient_0;
	}
}
