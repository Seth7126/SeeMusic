using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;

namespace UnityEngine.Networking
{
	// Token: 0x0200001E RID: 30
	public class UploadHandler : Object
	{
		// Token: 0x06000158 RID: 344 RVA: 0x000074A4 File Offset: 0x000056A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1165197, XrefRangeEnd = 1165199, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Release()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UploadHandler.NativeMethodInfoPtr_Release_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000159 RID: 345 RVA: 0x000074E8 File Offset: 0x000056E8
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UploadHandler()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UploadHandler>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UploadHandler.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600015A RID: 346 RVA: 0x00007534 File Offset: 0x00005734
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void Finalize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UploadHandler.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600015B RID: 347 RVA: 0x00007584 File Offset: 0x00005784
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1165199, XrefRangeEnd = 1165205, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UploadHandler.NativeMethodInfoPtr_Dispose_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x06000164 RID: 356 RVA: 0x00007844 File Offset: 0x00005A44
		// (set) Token: 0x0600015C RID: 348 RVA: 0x000075D4 File Offset: 0x000057D4
		public unsafe string contentType
		{
			get
			{
				return this.GetContentType();
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1165205, RefRangeEnd = 1165206, XrefRangeStart = 1165205, XrefRangeEnd = 1165205, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UploadHandler.NativeMethodInfoPtr_set_contentType_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600015D RID: 349 RVA: 0x00007630 File Offset: 0x00005830
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1165206, XrefRangeEnd = 1165208, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetContentType(string newContentType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(newContentType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UploadHandler.NativeMethodInfoPtr_SetContentType_Internal_Virtual_New_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600015E RID: 350 RVA: 0x00007694 File Offset: 0x00005894
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InternalSetContentType(string newContentType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(newContentType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UploadHandler.NativeMethodInfoPtr_InternalSetContentType_Private_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600015F RID: 351 RVA: 0x000076F0 File Offset: 0x000058F0
		// Note: this type is marked as 'beforefieldinit'.
		static UploadHandler()
		{
			Il2CppClassPointerStore<UploadHandler>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UnityWebRequestModule.dll", "UnityEngine.Networking", "UploadHandler");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UploadHandler>.NativeClassPtr);
			UploadHandler.NativeFieldInfoPtr_m_Ptr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UploadHandler>.NativeClassPtr, "m_Ptr");
			UploadHandler.NativeMethodInfoPtr_Release_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UploadHandler>.NativeClassPtr, 100663423);
			UploadHandler.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UploadHandler>.NativeClassPtr, 100663424);
			UploadHandler.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UploadHandler>.NativeClassPtr, 100663425);
			UploadHandler.NativeMethodInfoPtr_Dispose_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UploadHandler>.NativeClassPtr, 100663426);
			UploadHandler.NativeMethodInfoPtr_set_contentType_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UploadHandler>.NativeClassPtr, 100663427);
			UploadHandler.NativeMethodInfoPtr_SetContentType_Internal_Virtual_New_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UploadHandler>.NativeClassPtr, 100663428);
			UploadHandler.NativeMethodInfoPtr_InternalSetContentType_Private_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UploadHandler>.NativeClassPtr, 100663429);
			UploadHandler.InternalGetContentTypeDelegateField = IL2CPP.ResolveICall<UploadHandler.InternalGetContentTypeDelegate>("UnityEngine.Networking.UploadHandler::InternalGetContentType");
			UploadHandler.InternalGetProgressDelegateField = IL2CPP.ResolveICall<UploadHandler.InternalGetProgressDelegate>("UnityEngine.Networking.UploadHandler::InternalGetProgress");
		}

		// Token: 0x06000160 RID: 352 RVA: 0x00002290 File Offset: 0x00000490
		public UploadHandler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x06000161 RID: 353 RVA: 0x000077E0 File Offset: 0x000059E0
		// (set) Token: 0x06000162 RID: 354 RVA: 0x00007808 File Offset: 0x00005A08
		public unsafe IntPtr m_Ptr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UploadHandler.NativeFieldInfoPtr_m_Ptr);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UploadHandler.NativeFieldInfoPtr_m_Ptr)) = value;
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000163 RID: 355 RVA: 0x0000782C File Offset: 0x00005A2C
		public Il2CppStructArray<byte> data
		{
			get
			{
				return this.GetData();
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000165 RID: 357 RVA: 0x0000785C File Offset: 0x00005A5C
		public float progress
		{
			get
			{
				return this.GetProgress();
			}
		}

		// Token: 0x06000166 RID: 358 RVA: 0x00007874 File Offset: 0x00005A74
		public virtual Il2CppStructArray<byte> GetData()
		{
			return null;
		}

		// Token: 0x06000167 RID: 359 RVA: 0x00007888 File Offset: 0x00005A88
		public virtual string GetContentType()
		{
			return this.InternalGetContentType();
		}

		// Token: 0x06000168 RID: 360 RVA: 0x000078A0 File Offset: 0x00005AA0
		public virtual float GetProgress()
		{
			return this.InternalGetProgress();
		}

		// Token: 0x06000169 RID: 361 RVA: 0x000078B8 File Offset: 0x00005AB8
		public string InternalGetContentType()
		{
			IntPtr intPtr = UploadHandler.InternalGetContentTypeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600016A RID: 362 RVA: 0x000078E2 File Offset: 0x00005AE2
		public float InternalGetProgress()
		{
			return UploadHandler.InternalGetProgressDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x040000E1 RID: 225
		private static readonly IntPtr NativeFieldInfoPtr_m_Ptr;

		// Token: 0x040000E2 RID: 226
		private static readonly IntPtr NativeMethodInfoPtr_Release_Private_Void_0;

		// Token: 0x040000E3 RID: 227
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

		// Token: 0x040000E4 RID: 228
		private static readonly IntPtr NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0;

		// Token: 0x040000E5 RID: 229
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_New_Void_0;

		// Token: 0x040000E6 RID: 230
		private static readonly IntPtr NativeMethodInfoPtr_set_contentType_Public_set_Void_String_0;

		// Token: 0x040000E7 RID: 231
		private static readonly IntPtr NativeMethodInfoPtr_SetContentType_Internal_Virtual_New_Void_String_0;

		// Token: 0x040000E8 RID: 232
		private static readonly IntPtr NativeMethodInfoPtr_InternalSetContentType_Private_Void_String_0;

		// Token: 0x040000E9 RID: 233
		private static readonly UploadHandler.InternalGetContentTypeDelegate InternalGetContentTypeDelegateField;

		// Token: 0x040000EA RID: 234
		private static readonly UploadHandler.InternalGetProgressDelegate InternalGetProgressDelegateField;

		// Token: 0x0200001F RID: 31
		// (Invoke) Token: 0x0600016C RID: 364
		private delegate IntPtr InternalGetContentTypeDelegate(IntPtr @this);

		// Token: 0x02000020 RID: 32
		// (Invoke) Token: 0x0600016E RID: 366
		private delegate float InternalGetProgressDelegate(IntPtr @this);
	}
}
