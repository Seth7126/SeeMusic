using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Net
{
	// Token: 0x0200017C RID: 380
	public class ReceiveState : Object
	{
		// Token: 0x060015F3 RID: 5619 RVA: 0x00071C5C File Offset: 0x0006FE5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 589551, XrefRangeEnd = 589567, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ReceiveState(CommandStream connection)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ReceiveState>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(connection);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReceiveState.NativeMethodInfoPtr__ctor_Internal_Void_CommandStream_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060015F4 RID: 5620 RVA: 0x00071CC0 File Offset: 0x0006FEC0
		// Note: this type is marked as 'beforefieldinit'.
		static ReceiveState()
		{
			Il2CppClassPointerStore<ReceiveState>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net", "ReceiveState");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ReceiveState>.NativeClassPtr);
			ReceiveState.NativeFieldInfoPtr_Resp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReceiveState>.NativeClassPtr, "Resp");
			ReceiveState.NativeFieldInfoPtr_ValidThrough = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReceiveState>.NativeClassPtr, "ValidThrough");
			ReceiveState.NativeFieldInfoPtr_Buffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReceiveState>.NativeClassPtr, "Buffer");
			ReceiveState.NativeFieldInfoPtr_Connection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReceiveState>.NativeClassPtr, "Connection");
			ReceiveState.NativeMethodInfoPtr__ctor_Internal_Void_CommandStream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReceiveState>.NativeClassPtr, 100666163);
		}

		// Token: 0x060015F5 RID: 5621 RVA: 0x0000257C File Offset: 0x0000077C
		public ReceiveState(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000662 RID: 1634
		// (get) Token: 0x060015F6 RID: 5622 RVA: 0x00071D54 File Offset: 0x0006FF54
		// (set) Token: 0x060015F7 RID: 5623 RVA: 0x00071D88 File Offset: 0x0006FF88
		public unsafe ResponseDescription Resp
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReceiveState.NativeFieldInfoPtr_Resp);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ResponseDescription>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReceiveState.NativeFieldInfoPtr_Resp), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000663 RID: 1635
		// (get) Token: 0x060015F8 RID: 5624 RVA: 0x00071DB0 File Offset: 0x0006FFB0
		// (set) Token: 0x060015F9 RID: 5625 RVA: 0x00071DD8 File Offset: 0x0006FFD8
		public unsafe int ValidThrough
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReceiveState.NativeFieldInfoPtr_ValidThrough);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReceiveState.NativeFieldInfoPtr_ValidThrough)) = value;
			}
		}

		// Token: 0x17000664 RID: 1636
		// (get) Token: 0x060015FA RID: 5626 RVA: 0x00071DFC File Offset: 0x0006FFFC
		// (set) Token: 0x060015FB RID: 5627 RVA: 0x00071E30 File Offset: 0x00070030
		public unsafe Il2CppStructArray<byte> Buffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReceiveState.NativeFieldInfoPtr_Buffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReceiveState.NativeFieldInfoPtr_Buffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000665 RID: 1637
		// (get) Token: 0x060015FC RID: 5628 RVA: 0x00071E58 File Offset: 0x00070058
		// (set) Token: 0x060015FD RID: 5629 RVA: 0x00071E8C File Offset: 0x0007008C
		public unsafe CommandStream Connection
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReceiveState.NativeFieldInfoPtr_Connection);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CommandStream>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReceiveState.NativeFieldInfoPtr_Connection), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400120A RID: 4618
		private static readonly IntPtr NativeFieldInfoPtr_Resp;

		// Token: 0x0400120B RID: 4619
		private static readonly IntPtr NativeFieldInfoPtr_ValidThrough;

		// Token: 0x0400120C RID: 4620
		private static readonly IntPtr NativeFieldInfoPtr_Buffer;

		// Token: 0x0400120D RID: 4621
		private static readonly IntPtr NativeFieldInfoPtr_Connection;

		// Token: 0x0400120E RID: 4622
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_CommandStream_0;
	}
}
