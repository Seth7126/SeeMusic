using System;
using EnhancedUI.EnhancedScroller;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;

// Token: 0x02000339 RID: 825
[ObfuscatedName("MAPFGPLJKLL")]
public class InterfacePublicAbstractGeInIPEnSiGeANIPEnCAUnique : Il2CppObjectBase
{
	// Token: 0x060095F9 RID: 38393 RVA: 0x0031D768 File Offset: 0x0031B968
	[CallerCount(0)]
	public unsafe virtual int GetNumberOfCells(EnhancedScroller param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), InterfacePublicAbstractGeInIPEnSiGeANIPEnCAUnique.NativeMethodInfoPtr_GetNumberOfCells_Public_Abstract_Virtual_New_Int32_EnhancedScroller_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x060095FA RID: 38394 RVA: 0x0031D7DC File Offset: 0x0031B9DC
	[CallerCount(0)]
	public unsafe virtual float GetCellViewSize(EnhancedScroller param_1, int param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), InterfacePublicAbstractGeInIPEnSiGeANIPEnCAUnique.NativeMethodInfoPtr_GetCellViewSize_Public_Abstract_Virtual_New_Single_EnhancedScroller_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x060095FB RID: 38395 RVA: 0x0031D864 File Offset: 0x0031BA64
	[CallerCount(0)]
	public unsafe virtual EnhancedScrollerCellView GetCellView(EnhancedScroller param_1, int param_2, int param_3)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), InterfacePublicAbstractGeInIPEnSiGeANIPEnCAUnique.NativeMethodInfoPtr_GetCellView_Public_Abstract_Virtual_New_EnhancedScrollerCellView_EnhancedScroller_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<EnhancedScrollerCellView>(intPtr3) : null;
	}

	// Token: 0x060095FC RID: 38396 RVA: 0x0031D904 File Offset: 0x0031BB04
	// Note: this type is marked as 'beforefieldinit'.
	static InterfacePublicAbstractGeInIPEnSiGeANIPEnCAUnique()
	{
		Il2CppClassPointerStore<InterfacePublicAbstractGeInIPEnSiGeANIPEnCAUnique>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "MAPFGPLJKLL");
		InterfacePublicAbstractGeInIPEnSiGeANIPEnCAUnique.NativeMethodInfoPtr_GetNumberOfCells_Public_Abstract_Virtual_New_Int32_EnhancedScroller_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InterfacePublicAbstractGeInIPEnSiGeANIPEnCAUnique>.NativeClassPtr, 100686939);
		InterfacePublicAbstractGeInIPEnSiGeANIPEnCAUnique.NativeMethodInfoPtr_GetCellViewSize_Public_Abstract_Virtual_New_Single_EnhancedScroller_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InterfacePublicAbstractGeInIPEnSiGeANIPEnCAUnique>.NativeClassPtr, 100686940);
		InterfacePublicAbstractGeInIPEnSiGeANIPEnCAUnique.NativeMethodInfoPtr_GetCellView_Public_Abstract_Virtual_New_EnhancedScrollerCellView_EnhancedScroller_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InterfacePublicAbstractGeInIPEnSiGeANIPEnCAUnique>.NativeClassPtr, 100686941);
	}

	// Token: 0x060095FD RID: 38397 RVA: 0x000FAB5D File Offset: 0x000F8D5D
	public InterfacePublicAbstractGeInIPEnSiGeANIPEnCAUnique(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x0400798D RID: 31117
	private static readonly IntPtr NativeMethodInfoPtr_GetNumberOfCells_Public_Abstract_Virtual_New_Int32_EnhancedScroller_0;

	// Token: 0x0400798E RID: 31118
	private static readonly IntPtr NativeMethodInfoPtr_GetCellViewSize_Public_Abstract_Virtual_New_Single_EnhancedScroller_Int32_0;

	// Token: 0x0400798F RID: 31119
	private static readonly IntPtr NativeMethodInfoPtr_GetCellView_Public_Abstract_Virtual_New_EnhancedScrollerCellView_EnhancedScroller_Int32_Int32_0;
}
