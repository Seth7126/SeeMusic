using System;
using ForieroEngine;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;

// Token: 0x02000006 RID: 6
public class EventManagerTest : MonoBehaviour
{
	// Token: 0x0600007C RID: 124 RVA: 0x00004664 File Offset: 0x00002864
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1114527, XrefRangeEnd = 1114543, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Start()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventManagerTest.NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600007D RID: 125 RVA: 0x000046A8 File Offset: 0x000028A8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1114543, XrefRangeEnd = 1114551, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void B(EventManager.Test t)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref t;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventManagerTest.NativeMethodInfoPtr_B_Private_Void_Test_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600007E RID: 126 RVA: 0x000046FC File Offset: 0x000028FC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1114551, XrefRangeEnd = 1114564, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnDestroy()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventManagerTest.NativeMethodInfoPtr_OnDestroy_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600007F RID: 127 RVA: 0x00004740 File Offset: 0x00002940
	[CallerCount(28)]
	[CachedScanResults(RefRangeStart = 2610, RefRangeEnd = 2638, XrefRangeStart = 2610, XrefRangeEnd = 2638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe EventManagerTest()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EventManagerTest>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventManagerTest.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000080 RID: 128 RVA: 0x0000478C File Offset: 0x0000298C
	// Note: this type is marked as 'beforefieldinit'.
	static EventManagerTest()
	{
		Il2CppClassPointerStore<EventManagerTest>.NativeClassPtr = IL2CPP.GetIl2CppClass("ForieroEngine.dll", "", "EventManagerTest");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EventManagerTest>.NativeClassPtr);
		EventManagerTest.NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventManagerTest>.NativeClassPtr, 100663370);
		EventManagerTest.NativeMethodInfoPtr_B_Private_Void_Test_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventManagerTest>.NativeClassPtr, 100663371);
		EventManagerTest.NativeMethodInfoPtr_OnDestroy_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventManagerTest>.NativeClassPtr, 100663372);
		EventManagerTest.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventManagerTest>.NativeClassPtr, 100663373);
	}

	// Token: 0x06000081 RID: 129 RVA: 0x00002C74 File Offset: 0x00000E74
	public EventManagerTest(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x0400005F RID: 95
	private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

	// Token: 0x04000060 RID: 96
	private static readonly IntPtr NativeMethodInfoPtr_B_Private_Void_Test_0;

	// Token: 0x04000061 RID: 97
	private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Private_Void_0;

	// Token: 0x04000062 RID: 98
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
}
