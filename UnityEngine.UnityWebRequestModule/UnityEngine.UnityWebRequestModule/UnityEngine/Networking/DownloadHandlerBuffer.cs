using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Unity.Collections;

namespace UnityEngine.Networking
{
	// Token: 0x0200001D RID: 29
	public sealed class DownloadHandlerBuffer : DownloadHandler
	{
		// Token: 0x0600014E RID: 334 RVA: 0x00007210 File Offset: 0x00005410
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1165157, XrefRangeEnd = 1165159, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr Create(DownloadHandlerBuffer obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DownloadHandlerBuffer.NativeMethodInfoPtr_Create_Private_Static_IntPtr_DownloadHandlerBuffer_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600014F RID: 335 RVA: 0x00007268 File Offset: 0x00005468
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1165159, XrefRangeEnd = 1165161, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InternalCreateBuffer()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DownloadHandlerBuffer.NativeMethodInfoPtr_InternalCreateBuffer_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000150 RID: 336 RVA: 0x000072AC File Offset: 0x000054AC
		[CallerCount(19)]
		[CachedScanResults(RefRangeStart = 1165164, RefRangeEnd = 1165183, XrefRangeStart = 1165161, XrefRangeEnd = 1165164, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DownloadHandlerBuffer()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DownloadHandlerBuffer>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DownloadHandlerBuffer.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000151 RID: 337 RVA: 0x000072F8 File Offset: 0x000054F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1165183, XrefRangeEnd = 1165190, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override NativeArray<byte> GetNativeData()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DownloadHandlerBuffer.NativeMethodInfoPtr_GetNativeData_Protected_Virtual_NativeArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new NativeArray<byte>(intPtr);
		}

		// Token: 0x06000152 RID: 338 RVA: 0x00007344 File Offset: 0x00005544
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1165190, XrefRangeEnd = 1165197, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DownloadHandlerBuffer.NativeMethodInfoPtr_Dispose_Public_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000153 RID: 339 RVA: 0x00007388 File Offset: 0x00005588
		// Note: this type is marked as 'beforefieldinit'.
		static DownloadHandlerBuffer()
		{
			Il2CppClassPointerStore<DownloadHandlerBuffer>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UnityWebRequestModule.dll", "UnityEngine.Networking", "DownloadHandlerBuffer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DownloadHandlerBuffer>.NativeClassPtr);
			DownloadHandlerBuffer.NativeFieldInfoPtr_m_NativeData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DownloadHandlerBuffer>.NativeClassPtr, "m_NativeData");
			DownloadHandlerBuffer.NativeMethodInfoPtr_Create_Private_Static_IntPtr_DownloadHandlerBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DownloadHandlerBuffer>.NativeClassPtr, 100663418);
			DownloadHandlerBuffer.NativeMethodInfoPtr_InternalCreateBuffer_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DownloadHandlerBuffer>.NativeClassPtr, 100663419);
			DownloadHandlerBuffer.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DownloadHandlerBuffer>.NativeClassPtr, 100663420);
			DownloadHandlerBuffer.NativeMethodInfoPtr_GetNativeData_Protected_Virtual_NativeArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DownloadHandlerBuffer>.NativeClassPtr, 100663421);
			DownloadHandlerBuffer.NativeMethodInfoPtr_Dispose_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DownloadHandlerBuffer>.NativeClassPtr, 100663422);
		}

		// Token: 0x06000154 RID: 340 RVA: 0x00007430 File Offset: 0x00005630
		public DownloadHandlerBuffer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000155 RID: 341 RVA: 0x0000743C File Offset: 0x0000563C
		// (set) Token: 0x06000156 RID: 342 RVA: 0x0000746E File Offset: 0x0000566E
		public NativeArray<byte> m_NativeData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DownloadHandlerBuffer.NativeFieldInfoPtr_m_NativeData);
				return new NativeArray<byte>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeArray<byte>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DownloadHandlerBuffer.NativeFieldInfoPtr_m_NativeData), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NativeArray<byte>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x06000157 RID: 343 RVA: 0x00002B26 File Offset: 0x00000D26
		public static string GetContent(UnityWebRequest www)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x040000DB RID: 219
		private static readonly IntPtr NativeFieldInfoPtr_m_NativeData;

		// Token: 0x040000DC RID: 220
		private static readonly IntPtr NativeMethodInfoPtr_Create_Private_Static_IntPtr_DownloadHandlerBuffer_0;

		// Token: 0x040000DD RID: 221
		private static readonly IntPtr NativeMethodInfoPtr_InternalCreateBuffer_Private_Void_0;

		// Token: 0x040000DE RID: 222
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040000DF RID: 223
		private static readonly IntPtr NativeMethodInfoPtr_GetNativeData_Protected_Virtual_NativeArray_1_Byte_0;

		// Token: 0x040000E0 RID: 224
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Void_0;
	}
}
