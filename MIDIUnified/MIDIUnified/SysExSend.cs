using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine;

// Token: 0x0200000C RID: 12
public class SysExSend : MonoBehaviour
{
	// Token: 0x060000AB RID: 171 RVA: 0x00004B84 File Offset: 0x00002D84
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 942288, XrefRangeEnd = 942301, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Start()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SysExSend.NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060000AC RID: 172 RVA: 0x00004BC8 File Offset: 0x00002DC8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 942301, XrefRangeEnd = 942314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnDestroy()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SysExSend.NativeMethodInfoPtr_OnDestroy_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060000AD RID: 173 RVA: 0x00004C0C File Offset: 0x00002E0C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 942314, XrefRangeEnd = 942324, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SysExMessage(Il2CppStructArray<byte> bytes, int deviceId)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(bytes);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref deviceId;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SysExSend.NativeMethodInfoPtr_SysExMessage_Private_Void_Il2CppStructArray_1_Byte_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060000AE RID: 174 RVA: 0x00004C78 File Offset: 0x00002E78
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 942324, XrefRangeEnd = 942346, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnGUI()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SysExSend.NativeMethodInfoPtr_OnGUI_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060000AF RID: 175 RVA: 0x00004CBC File Offset: 0x00002EBC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 942346, XrefRangeEnd = 942351, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe SysExSend()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SysExSend>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SysExSend.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060000B0 RID: 176 RVA: 0x00004D08 File Offset: 0x00002F08
	// Note: this type is marked as 'beforefieldinit'.
	static SysExSend()
	{
		Il2CppClassPointerStore<SysExSend>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "", "SysExSend");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SysExSend>.NativeClassPtr);
		SysExSend.NativeFieldInfoPtr_dataStr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SysExSend>.NativeClassPtr, "dataStr");
		SysExSend.NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SysExSend>.NativeClassPtr, 100663360);
		SysExSend.NativeMethodInfoPtr_OnDestroy_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SysExSend>.NativeClassPtr, 100663361);
		SysExSend.NativeMethodInfoPtr_SysExMessage_Private_Void_Il2CppStructArray_1_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SysExSend>.NativeClassPtr, 100663362);
		SysExSend.NativeMethodInfoPtr_OnGUI_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SysExSend>.NativeClassPtr, 100663363);
		SysExSend.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SysExSend>.NativeClassPtr, 100663364);
	}

	// Token: 0x060000B1 RID: 177 RVA: 0x00002160 File Offset: 0x00000360
	public SysExSend(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x17000031 RID: 49
	// (get) Token: 0x060000B2 RID: 178 RVA: 0x00004DB0 File Offset: 0x00002FB0
	// (set) Token: 0x060000B3 RID: 179 RVA: 0x00004DD9 File Offset: 0x00002FD9
	public unsafe string dataStr
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SysExSend.NativeFieldInfoPtr_dataStr);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SysExSend.NativeFieldInfoPtr_dataStr), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x0400006B RID: 107
	private static readonly IntPtr NativeFieldInfoPtr_dataStr;

	// Token: 0x0400006C RID: 108
	private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

	// Token: 0x0400006D RID: 109
	private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Private_Void_0;

	// Token: 0x0400006E RID: 110
	private static readonly IntPtr NativeMethodInfoPtr_SysExMessage_Private_Void_Il2CppStructArray_1_Byte_Int32_0;

	// Token: 0x0400006F RID: 111
	private static readonly IntPtr NativeMethodInfoPtr_OnGUI_Private_Void_0;

	// Token: 0x04000070 RID: 112
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
}
