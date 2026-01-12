using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Net.Sockets;

namespace Il2CppSystem.Net
{
	// Token: 0x02000192 RID: 402
	[Serializable]
	public class EndPoint : Object
	{
		// Token: 0x1700070C RID: 1804
		// (get) Token: 0x0600179E RID: 6046 RVA: 0x0007A000 File Offset: 0x00078200
		public unsafe virtual AddressFamily AddressFamily
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 591784, XrefRangeEnd = 591787, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), EndPoint.NativeMethodInfoPtr_get_AddressFamily_Public_Virtual_New_get_AddressFamily_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600179F RID: 6047 RVA: 0x0007A05C File Offset: 0x0007825C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 591787, XrefRangeEnd = 591790, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual SocketAddress Serialize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), EndPoint.NativeMethodInfoPtr_Serialize_Public_Virtual_New_SocketAddress_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SocketAddress>(intPtr3) : null;
		}

		// Token: 0x060017A0 RID: 6048 RVA: 0x0007A0C0 File Offset: 0x000782C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 591790, XrefRangeEnd = 591793, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual EndPoint Create(SocketAddress socketAddress)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(socketAddress);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), EndPoint.NativeMethodInfoPtr_Create_Public_Virtual_New_EndPoint_SocketAddress_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<EndPoint>(intPtr3) : null;
			}
		}

		// Token: 0x060017A1 RID: 6049 RVA: 0x0007A138 File Offset: 0x00078338
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EndPoint()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EndPoint>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EndPoint.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060017A2 RID: 6050 RVA: 0x0007A184 File Offset: 0x00078384
		// Note: this type is marked as 'beforefieldinit'.
		static EndPoint()
		{
			Il2CppClassPointerStore<EndPoint>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net", "EndPoint");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EndPoint>.NativeClassPtr);
			EndPoint.NativeMethodInfoPtr_get_AddressFamily_Public_Virtual_New_get_AddressFamily_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EndPoint>.NativeClassPtr, 100666351);
			EndPoint.NativeMethodInfoPtr_Serialize_Public_Virtual_New_SocketAddress_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EndPoint>.NativeClassPtr, 100666352);
			EndPoint.NativeMethodInfoPtr_Create_Public_Virtual_New_EndPoint_SocketAddress_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EndPoint>.NativeClassPtr, 100666353);
			EndPoint.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EndPoint>.NativeClassPtr, 100666354);
		}

		// Token: 0x060017A3 RID: 6051 RVA: 0x0000257C File Offset: 0x0000077C
		public EndPoint(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400135A RID: 4954
		private static readonly IntPtr NativeMethodInfoPtr_get_AddressFamily_Public_Virtual_New_get_AddressFamily_0;

		// Token: 0x0400135B RID: 4955
		private static readonly IntPtr NativeMethodInfoPtr_Serialize_Public_Virtual_New_SocketAddress_0;

		// Token: 0x0400135C RID: 4956
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Virtual_New_EndPoint_SocketAddress_0;

		// Token: 0x0400135D RID: 4957
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
