using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Token: 0x020003DF RID: 991
public class MinimizeBar : Selectable
{
	// Token: 0x0600B15F RID: 45407 RVA: 0x003ABCF4 File Offset: 0x003A9EF4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 418936, XrefRangeEnd = 418937, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void Method_Public_Virtual_New_Void_PointerEventData_0(PointerEventData param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MinimizeBar.NativeMethodInfoPtr_Method_Public_Virtual_New_Void_PointerEventData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600B160 RID: 45408 RVA: 0x003ABD58 File Offset: 0x003A9F58
	[CallerCount(14744)]
	[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Update()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MinimizeBar.NativeMethodInfoPtr_Update_Private_Void_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600B161 RID: 45409 RVA: 0x003ABD9C File Offset: 0x003A9F9C
	[CallerCount(14744)]
	[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public new unsafe void Start()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MinimizeBar.NativeMethodInfoPtr_Start_Private_Void_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600B162 RID: 45410 RVA: 0x003ABDE0 File Offset: 0x003A9FE0
	[CallerCount(14744)]
	[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MinimizeBar.NativeMethodInfoPtr_Method_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600B163 RID: 45411 RVA: 0x003ABE24 File Offset: 0x003AA024
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 418937, XrefRangeEnd = 418962, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void Method_Protected_Virtual_New_Void_PointerEventData_Camera_0(PointerEventData param_1, Camera param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MinimizeBar.NativeMethodInfoPtr_Method_Protected_Virtual_New_Void_PointerEventData_Camera_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600B164 RID: 45412 RVA: 0x003ABEA0 File Offset: 0x003AA0A0
	[CallerCount(0)]
	public unsafe virtual void OnInitializePotentialDrag(PointerEventData param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MinimizeBar.NativeMethodInfoPtr_OnInitializePotentialDrag_Public_Virtual_New_Void_PointerEventData_8), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600B165 RID: 45413 RVA: 0x003ABF04 File Offset: 0x003AA104
	[CallerCount(14744)]
	[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MinimizeBar.NativeMethodInfoPtr_Method_Private_Void_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600B166 RID: 45414 RVA: 0x003ABF48 File Offset: 0x003AA148
	[CallerCount(14744)]
	[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_2()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MinimizeBar.NativeMethodInfoPtr_Method_Private_Void_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600B167 RID: 45415 RVA: 0x003ABF8C File Offset: 0x003AA18C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 418962, XrefRangeEnd = 418963, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void OnDrag(PointerEventData param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MinimizeBar.NativeMethodInfoPtr_OnDrag_Public_Virtual_New_Void_PointerEventData_8), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600B168 RID: 45416 RVA: 0x003ABFF0 File Offset: 0x003AA1F0
	[CallerCount(14744)]
	[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void Method_Public_Virtual_Final_New_Void_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MinimizeBar.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600B169 RID: 45417 RVA: 0x003AC034 File Offset: 0x003AA234
	[CallerCount(0)]
	public unsafe bool Method_Private_Boolean_PointerEventData_PDM_0(PointerEventData param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MinimizeBar.NativeMethodInfoPtr_Method_Private_Boolean_PointerEventData_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x0600B16A RID: 45418 RVA: 0x003AC09C File Offset: 0x003AA29C
	[CallerCount(14744)]
	[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_3()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MinimizeBar.NativeMethodInfoPtr_Method_Private_Void_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600B16B RID: 45419 RVA: 0x003AC0E0 File Offset: 0x003AA2E0
	[CallerCount(14744)]
	[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void LayoutComplete()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MinimizeBar.NativeMethodInfoPtr_LayoutComplete_Public_Virtual_Final_New_Void_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600B16C RID: 45420 RVA: 0x003AC124 File Offset: 0x003AA324
	[CallerCount(14744)]
	[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_4()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MinimizeBar.NativeMethodInfoPtr_Method_Private_Void_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600B16D RID: 45421 RVA: 0x003AC168 File Offset: 0x003AA368
	[CallerCount(0)]
	public unsafe virtual void Method_Public_Virtual_New_Void_PointerEventData_1(PointerEventData param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MinimizeBar.NativeMethodInfoPtr_Method_Public_Virtual_New_Void_PointerEventData_1), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600B16E RID: 45422 RVA: 0x003AC1CC File Offset: 0x003AA3CC
	[CallerCount(0)]
	public unsafe virtual void Method_Public_Virtual_New_Void_PointerEventData_2(PointerEventData param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MinimizeBar.NativeMethodInfoPtr_Method_Public_Virtual_New_Void_PointerEventData_2), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600B16F RID: 45423 RVA: 0x003AC230 File Offset: 0x003AA430
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 418963, XrefRangeEnd = 418964, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void Method_Public_Virtual_New_Void_PointerEventData_3(PointerEventData param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MinimizeBar.NativeMethodInfoPtr_Method_Public_Virtual_New_Void_PointerEventData_3), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600B170 RID: 45424 RVA: 0x003AC294 File Offset: 0x003AA494
	[CallerCount(0)]
	public unsafe bool Method_Private_Boolean_PointerEventData_0(PointerEventData param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MinimizeBar.NativeMethodInfoPtr_Method_Private_Boolean_PointerEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x0600B171 RID: 45425 RVA: 0x003AC2FC File Offset: 0x003AA4FC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual Transform Method_Private_Virtual_Final_New_Transform_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MinimizeBar.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_Transform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr3) : null;
	}

	// Token: 0x0600B172 RID: 45426 RVA: 0x003AC354 File Offset: 0x003AA554
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 418964, XrefRangeEnd = 418989, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void Method_Protected_Virtual_New_Void_PointerEventData_Camera_1(PointerEventData param_1, Camera param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MinimizeBar.NativeMethodInfoPtr_Method_Protected_Virtual_New_Void_PointerEventData_Camera_1), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600B173 RID: 45427 RVA: 0x003AC3D0 File Offset: 0x003AA5D0
	[CallerCount(0)]
	public unsafe bool Method_Private_Boolean_PointerEventData_PDM_1(PointerEventData param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MinimizeBar.NativeMethodInfoPtr_Method_Private_Boolean_PointerEventData_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x0600B174 RID: 45428 RVA: 0x003AC438 File Offset: 0x003AA638
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 418989, XrefRangeEnd = 419015, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void Method_Protected_Virtual_New_Void_PointerEventData_Camera_2(PointerEventData param_1, Camera param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MinimizeBar.NativeMethodInfoPtr_Method_Protected_Virtual_New_Void_PointerEventData_Camera_2), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600B175 RID: 45429 RVA: 0x003AC4B4 File Offset: 0x003AA6B4
	[CallerCount(14744)]
	[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void GraphicUpdateComplete()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MinimizeBar.NativeMethodInfoPtr_GraphicUpdateComplete_Public_Virtual_Final_New_Void_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600B176 RID: 45430 RVA: 0x003AC4F8 File Offset: 0x003AA6F8
	[CallerCount(0)]
	public unsafe virtual void Method_Public_Virtual_New_Void_PointerEventData_4(PointerEventData param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MinimizeBar.NativeMethodInfoPtr_Method_Public_Virtual_New_Void_PointerEventData_4), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600B177 RID: 45431 RVA: 0x003AC55C File Offset: 0x003AA75C
	[CallerCount(14744)]
	[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void Method_Public_Virtual_Final_New_Void_CanvasUpdate_0(CanvasUpdate param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MinimizeBar.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_CanvasUpdate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600B178 RID: 45432 RVA: 0x003AC5B0 File Offset: 0x003AA7B0
	[CallerCount(14744)]
	[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void Method_Public_Virtual_Final_New_Void_CanvasUpdate_1(CanvasUpdate param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MinimizeBar.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_CanvasUpdate_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600B179 RID: 45433 RVA: 0x003AC604 File Offset: 0x003AA804
	[CallerCount(0)]
	public unsafe virtual void Method_Public_Virtual_New_Void_PointerEventData_5(PointerEventData param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MinimizeBar.NativeMethodInfoPtr_Method_Public_Virtual_New_Void_PointerEventData_5), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600B17A RID: 45434 RVA: 0x003AC668 File Offset: 0x003AA868
	[CallerCount(0)]
	public unsafe bool Method_Private_Boolean_PointerEventData_1(PointerEventData param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MinimizeBar.NativeMethodInfoPtr_Method_Private_Boolean_PointerEventData_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x0600B17B RID: 45435 RVA: 0x003AC6D0 File Offset: 0x003AA8D0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 419015, XrefRangeEnd = 419040, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void Method_Protected_Virtual_New_Void_PointerEventData_Camera_3(PointerEventData param_1, Camera param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MinimizeBar.NativeMethodInfoPtr_Method_Protected_Virtual_New_Void_PointerEventData_Camera_3), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600B17C RID: 45436 RVA: 0x003AC74C File Offset: 0x003AA94C
	[CallerCount(14744)]
	[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void Method_Public_Virtual_Final_New_Void_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MinimizeBar.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600B17D RID: 45437 RVA: 0x003AC790 File Offset: 0x003AA990
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 419040, XrefRangeEnd = 419041, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void Method_Public_Virtual_New_Void_PointerEventData_6(PointerEventData param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MinimizeBar.NativeMethodInfoPtr_Method_Public_Virtual_New_Void_PointerEventData_6), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600B17E RID: 45438 RVA: 0x003AC7F4 File Offset: 0x003AA9F4
	[CallerCount(14744)]
	[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void Rebuild(CanvasUpdate param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MinimizeBar.NativeMethodInfoPtr_Rebuild_Public_Virtual_Final_New_Void_CanvasUpdate_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600B17F RID: 45439 RVA: 0x003AC848 File Offset: 0x003AAA48
	[CallerCount(0)]
	public unsafe bool Method_Private_Boolean_PointerEventData_2(PointerEventData param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MinimizeBar.NativeMethodInfoPtr_Method_Private_Boolean_PointerEventData_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x0600B180 RID: 45440 RVA: 0x003AC8B0 File Offset: 0x003AAAB0
	[CallerCount(14744)]
	[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_5()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MinimizeBar.NativeMethodInfoPtr_Method_Private_Void_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600B181 RID: 45441 RVA: 0x003AC8F4 File Offset: 0x003AAAF4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 419041, XrefRangeEnd = 419066, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void Method_Protected_Virtual_New_Void_PointerEventData_Camera_4(PointerEventData param_1, Camera param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MinimizeBar.NativeMethodInfoPtr_Method_Protected_Virtual_New_Void_PointerEventData_Camera_4), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600B182 RID: 45442 RVA: 0x003AC970 File Offset: 0x003AAB70
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 419066, XrefRangeEnd = 419070, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe MinimizeBar()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MinimizeBar>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MinimizeBar.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600B183 RID: 45443 RVA: 0x003AC9BC File Offset: 0x003AABBC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 419070, XrefRangeEnd = 419071, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override void OnMove(AxisEventData param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MinimizeBar.NativeMethodInfoPtr_OnMove_Public_Virtual_Void_AxisEventData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600B184 RID: 45444 RVA: 0x003ACA20 File Offset: 0x003AAC20
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 419071, XrefRangeEnd = 419096, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void Method_Protected_Virtual_New_Void_PointerEventData_Camera_5(PointerEventData param_1, Camera param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MinimizeBar.NativeMethodInfoPtr_Method_Protected_Virtual_New_Void_PointerEventData_Camera_5), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600B185 RID: 45445 RVA: 0x003ACA9C File Offset: 0x003AAC9C
	[CallerCount(14744)]
	[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void Method_Public_Virtual_Final_New_Void_CanvasUpdate_2(CanvasUpdate param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MinimizeBar.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_CanvasUpdate_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600B186 RID: 45446 RVA: 0x003ACAF0 File Offset: 0x003AACF0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 419096, XrefRangeEnd = 419097, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void Method_Public_Virtual_New_Void_PointerEventData_7(PointerEventData param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MinimizeBar.NativeMethodInfoPtr_Method_Public_Virtual_New_Void_PointerEventData_7), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600B187 RID: 45447 RVA: 0x003ACB54 File Offset: 0x003AAD54
	[CallerCount(14744)]
	[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void Method_Public_Virtual_Final_New_Void_2()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MinimizeBar.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600B188 RID: 45448 RVA: 0x003ACB98 File Offset: 0x003AAD98
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 419097, XrefRangeEnd = 419102, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override void OnPointerUp(PointerEventData param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MinimizeBar.NativeMethodInfoPtr_OnPointerUp_Public_Virtual_Void_PointerEventData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600B189 RID: 45449 RVA: 0x003ACBFC File Offset: 0x003AADFC
	[CallerCount(14744)]
	[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void Method_Public_Virtual_Final_New_Void_3()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MinimizeBar.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600B18A RID: 45450 RVA: 0x003ACC40 File Offset: 0x003AAE40
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual Transform UnityEngine_UI_ICanvasElement_get_transform()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MinimizeBar.NativeMethodInfoPtr_UnityEngine_UI_ICanvasElement_get_transform_Private_Virtual_Final_New_Transform_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr3) : null;
	}

	// Token: 0x0600B18B RID: 45451 RVA: 0x003ACC98 File Offset: 0x003AAE98
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 419102, XrefRangeEnd = 419106, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override void OnPointerDown(PointerEventData param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MinimizeBar.NativeMethodInfoPtr_OnPointerDown_Public_Virtual_Void_PointerEventData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600B18C RID: 45452 RVA: 0x003ACCFC File Offset: 0x003AAEFC
	[CallerCount(14744)]
	[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void Method_Public_Virtual_Final_New_Void_4()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MinimizeBar.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600B18D RID: 45453 RVA: 0x003ACD40 File Offset: 0x003AAF40
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 419106, XrefRangeEnd = 419131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void Method_Protected_Virtual_New_Void_PointerEventData_Camera_6(PointerEventData param_1, Camera param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MinimizeBar.NativeMethodInfoPtr_Method_Protected_Virtual_New_Void_PointerEventData_Camera_6), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600B18E RID: 45454 RVA: 0x003ACDBC File Offset: 0x003AAFBC
	[CallerCount(0)]
	public unsafe bool Method_Private_Boolean_PointerEventData_PDM_2(PointerEventData param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MinimizeBar.NativeMethodInfoPtr_Method_Private_Boolean_PointerEventData_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x0600B18F RID: 45455 RVA: 0x003ACE24 File Offset: 0x003AB024
	// Note: this type is marked as 'beforefieldinit'.
	static MinimizeBar()
	{
		Il2CppClassPointerStore<MinimizeBar>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "MinimizeBar");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MinimizeBar>.NativeClassPtr);
		MinimizeBar.NativeFieldInfoPtr_field_Private_Single_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MinimizeBar>.NativeClassPtr, "ADBEPIJBDLO");
		MinimizeBar.NativeFieldInfoPtr_field_Private_Vector3_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MinimizeBar>.NativeClassPtr, "MPNDHHDFGNG");
		MinimizeBar.NativeFieldInfoPtr_rt = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MinimizeBar>.NativeClassPtr, "rt");
		MinimizeBar.NativeFieldInfoPtr_field_Private_Single_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MinimizeBar>.NativeClassPtr, "BABBDKLKJGD");
		MinimizeBar.NativeMethodInfoPtr_Method_Public_Virtual_New_Void_PointerEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinimizeBar>.NativeClassPtr, 100691486);
		MinimizeBar.NativeMethodInfoPtr_Update_Private_Void_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinimizeBar>.NativeClassPtr, 100691487);
		MinimizeBar.NativeMethodInfoPtr_Start_Private_Void_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinimizeBar>.NativeClassPtr, 100691488);
		MinimizeBar.NativeMethodInfoPtr_Method_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinimizeBar>.NativeClassPtr, 100691489);
		MinimizeBar.NativeMethodInfoPtr_Method_Protected_Virtual_New_Void_PointerEventData_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinimizeBar>.NativeClassPtr, 100691490);
		MinimizeBar.NativeMethodInfoPtr_OnInitializePotentialDrag_Public_Virtual_New_Void_PointerEventData_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinimizeBar>.NativeClassPtr, 100691491);
		MinimizeBar.NativeMethodInfoPtr_Method_Private_Void_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinimizeBar>.NativeClassPtr, 100691492);
		MinimizeBar.NativeMethodInfoPtr_Method_Private_Void_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinimizeBar>.NativeClassPtr, 100691493);
		MinimizeBar.NativeMethodInfoPtr_OnDrag_Public_Virtual_New_Void_PointerEventData_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinimizeBar>.NativeClassPtr, 100691494);
		MinimizeBar.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinimizeBar>.NativeClassPtr, 100691495);
		MinimizeBar.NativeMethodInfoPtr_Method_Private_Boolean_PointerEventData_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinimizeBar>.NativeClassPtr, 100691496);
		MinimizeBar.NativeMethodInfoPtr_Method_Private_Void_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinimizeBar>.NativeClassPtr, 100691497);
		MinimizeBar.NativeMethodInfoPtr_LayoutComplete_Public_Virtual_Final_New_Void_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinimizeBar>.NativeClassPtr, 100691498);
		MinimizeBar.NativeMethodInfoPtr_Method_Private_Void_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinimizeBar>.NativeClassPtr, 100691499);
		MinimizeBar.NativeMethodInfoPtr_Method_Public_Virtual_New_Void_PointerEventData_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinimizeBar>.NativeClassPtr, 100691500);
		MinimizeBar.NativeMethodInfoPtr_Method_Public_Virtual_New_Void_PointerEventData_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinimizeBar>.NativeClassPtr, 100691501);
		MinimizeBar.NativeMethodInfoPtr_Method_Public_Virtual_New_Void_PointerEventData_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinimizeBar>.NativeClassPtr, 100691502);
		MinimizeBar.NativeMethodInfoPtr_Method_Private_Boolean_PointerEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinimizeBar>.NativeClassPtr, 100691503);
		MinimizeBar.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinimizeBar>.NativeClassPtr, 100691504);
		MinimizeBar.NativeMethodInfoPtr_Method_Protected_Virtual_New_Void_PointerEventData_Camera_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinimizeBar>.NativeClassPtr, 100691505);
		MinimizeBar.NativeMethodInfoPtr_Method_Private_Boolean_PointerEventData_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinimizeBar>.NativeClassPtr, 100691506);
		MinimizeBar.NativeMethodInfoPtr_Method_Protected_Virtual_New_Void_PointerEventData_Camera_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinimizeBar>.NativeClassPtr, 100691507);
		MinimizeBar.NativeMethodInfoPtr_GraphicUpdateComplete_Public_Virtual_Final_New_Void_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinimizeBar>.NativeClassPtr, 100691508);
		MinimizeBar.NativeMethodInfoPtr_Method_Public_Virtual_New_Void_PointerEventData_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinimizeBar>.NativeClassPtr, 100691509);
		MinimizeBar.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_CanvasUpdate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinimizeBar>.NativeClassPtr, 100691510);
		MinimizeBar.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_CanvasUpdate_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinimizeBar>.NativeClassPtr, 100691511);
		MinimizeBar.NativeMethodInfoPtr_Method_Public_Virtual_New_Void_PointerEventData_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinimizeBar>.NativeClassPtr, 100691512);
		MinimizeBar.NativeMethodInfoPtr_Method_Private_Boolean_PointerEventData_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinimizeBar>.NativeClassPtr, 100691513);
		MinimizeBar.NativeMethodInfoPtr_Method_Protected_Virtual_New_Void_PointerEventData_Camera_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinimizeBar>.NativeClassPtr, 100691514);
		MinimizeBar.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinimizeBar>.NativeClassPtr, 100691515);
		MinimizeBar.NativeMethodInfoPtr_Method_Public_Virtual_New_Void_PointerEventData_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinimizeBar>.NativeClassPtr, 100691516);
		MinimizeBar.NativeMethodInfoPtr_Rebuild_Public_Virtual_Final_New_Void_CanvasUpdate_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinimizeBar>.NativeClassPtr, 100691517);
		MinimizeBar.NativeMethodInfoPtr_Method_Private_Boolean_PointerEventData_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinimizeBar>.NativeClassPtr, 100691518);
		MinimizeBar.NativeMethodInfoPtr_Method_Private_Void_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinimizeBar>.NativeClassPtr, 100691519);
		MinimizeBar.NativeMethodInfoPtr_Method_Protected_Virtual_New_Void_PointerEventData_Camera_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinimizeBar>.NativeClassPtr, 100691520);
		MinimizeBar.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinimizeBar>.NativeClassPtr, 100691521);
		MinimizeBar.NativeMethodInfoPtr_OnMove_Public_Virtual_Void_AxisEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinimizeBar>.NativeClassPtr, 100691522);
		MinimizeBar.NativeMethodInfoPtr_Method_Protected_Virtual_New_Void_PointerEventData_Camera_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinimizeBar>.NativeClassPtr, 100691523);
		MinimizeBar.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_CanvasUpdate_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinimizeBar>.NativeClassPtr, 100691524);
		MinimizeBar.NativeMethodInfoPtr_Method_Public_Virtual_New_Void_PointerEventData_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinimizeBar>.NativeClassPtr, 100691525);
		MinimizeBar.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinimizeBar>.NativeClassPtr, 100691526);
		MinimizeBar.NativeMethodInfoPtr_OnPointerUp_Public_Virtual_Void_PointerEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinimizeBar>.NativeClassPtr, 100691527);
		MinimizeBar.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinimizeBar>.NativeClassPtr, 100691528);
		MinimizeBar.NativeMethodInfoPtr_UnityEngine_UI_ICanvasElement_get_transform_Private_Virtual_Final_New_Transform_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinimizeBar>.NativeClassPtr, 100691529);
		MinimizeBar.NativeMethodInfoPtr_OnPointerDown_Public_Virtual_Void_PointerEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinimizeBar>.NativeClassPtr, 100691530);
		MinimizeBar.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinimizeBar>.NativeClassPtr, 100691531);
		MinimizeBar.NativeMethodInfoPtr_Method_Protected_Virtual_New_Void_PointerEventData_Camera_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinimizeBar>.NativeClassPtr, 100691532);
		MinimizeBar.NativeMethodInfoPtr_Method_Private_Boolean_PointerEventData_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinimizeBar>.NativeClassPtr, 100691533);
	}

	// Token: 0x0600B190 RID: 45456 RVA: 0x000C8DE0 File Offset: 0x000C6FE0
	public MinimizeBar(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x1700221C RID: 8732
	// (get) Token: 0x0600B191 RID: 45457 RVA: 0x003AD264 File Offset: 0x003AB464
	// (set) Token: 0x0600B192 RID: 45458 RVA: 0x003AD28C File Offset: 0x003AB48C
	public unsafe float field_Private_Single_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MinimizeBar.NativeFieldInfoPtr_field_Private_Single_0);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MinimizeBar.NativeFieldInfoPtr_field_Private_Single_0)) = value;
		}
	}

	// Token: 0x1700221D RID: 8733
	// (get) Token: 0x0600B193 RID: 45459 RVA: 0x003AD2B0 File Offset: 0x003AB4B0
	// (set) Token: 0x0600B194 RID: 45460 RVA: 0x003AD2D8 File Offset: 0x003AB4D8
	public unsafe Vector3 field_Private_Vector3_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MinimizeBar.NativeFieldInfoPtr_field_Private_Vector3_0);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MinimizeBar.NativeFieldInfoPtr_field_Private_Vector3_0)) = value;
		}
	}

	// Token: 0x1700221E RID: 8734
	// (get) Token: 0x0600B195 RID: 45461 RVA: 0x003AD2FC File Offset: 0x003AB4FC
	// (set) Token: 0x0600B196 RID: 45462 RVA: 0x003AD330 File Offset: 0x003AB530
	public unsafe RectTransform rt
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MinimizeBar.NativeFieldInfoPtr_rt);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MinimizeBar.NativeFieldInfoPtr_rt), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700221F RID: 8735
	// (get) Token: 0x0600B197 RID: 45463 RVA: 0x003AD358 File Offset: 0x003AB558
	// (set) Token: 0x0600B198 RID: 45464 RVA: 0x003AD380 File Offset: 0x003AB580
	public unsafe float field_Private_Single_1
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MinimizeBar.NativeFieldInfoPtr_field_Private_Single_1);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MinimizeBar.NativeFieldInfoPtr_field_Private_Single_1)) = value;
		}
	}

	// Token: 0x04009005 RID: 36869
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_0;

	// Token: 0x04009006 RID: 36870
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Vector3_0;

	// Token: 0x04009007 RID: 36871
	private static readonly IntPtr NativeFieldInfoPtr_rt;

	// Token: 0x04009008 RID: 36872
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_1;

	// Token: 0x04009009 RID: 36873
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_New_Void_PointerEventData_0;

	// Token: 0x0400900A RID: 36874
	private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_6;

	// Token: 0x0400900B RID: 36875
	private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_6;

	// Token: 0x0400900C RID: 36876
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_0;

	// Token: 0x0400900D RID: 36877
	private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Virtual_New_Void_PointerEventData_Camera_0;

	// Token: 0x0400900E RID: 36878
	private static readonly IntPtr NativeMethodInfoPtr_OnInitializePotentialDrag_Public_Virtual_New_Void_PointerEventData_8;

	// Token: 0x0400900F RID: 36879
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_1;

	// Token: 0x04009010 RID: 36880
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_2;

	// Token: 0x04009011 RID: 36881
	private static readonly IntPtr NativeMethodInfoPtr_OnDrag_Public_Virtual_New_Void_PointerEventData_8;

	// Token: 0x04009012 RID: 36882
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_0;

	// Token: 0x04009013 RID: 36883
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Boolean_PointerEventData_PDM_0;

	// Token: 0x04009014 RID: 36884
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_3;

	// Token: 0x04009015 RID: 36885
	private static readonly IntPtr NativeMethodInfoPtr_LayoutComplete_Public_Virtual_Final_New_Void_5;

	// Token: 0x04009016 RID: 36886
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_4;

	// Token: 0x04009017 RID: 36887
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_New_Void_PointerEventData_1;

	// Token: 0x04009018 RID: 36888
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_New_Void_PointerEventData_2;

	// Token: 0x04009019 RID: 36889
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_New_Void_PointerEventData_3;

	// Token: 0x0400901A RID: 36890
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Boolean_PointerEventData_0;

	// Token: 0x0400901B RID: 36891
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Virtual_Final_New_Transform_0;

	// Token: 0x0400901C RID: 36892
	private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Virtual_New_Void_PointerEventData_Camera_1;

	// Token: 0x0400901D RID: 36893
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Boolean_PointerEventData_PDM_1;

	// Token: 0x0400901E RID: 36894
	private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Virtual_New_Void_PointerEventData_Camera_2;

	// Token: 0x0400901F RID: 36895
	private static readonly IntPtr NativeMethodInfoPtr_GraphicUpdateComplete_Public_Virtual_Final_New_Void_5;

	// Token: 0x04009020 RID: 36896
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_New_Void_PointerEventData_4;

	// Token: 0x04009021 RID: 36897
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_CanvasUpdate_0;

	// Token: 0x04009022 RID: 36898
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_CanvasUpdate_1;

	// Token: 0x04009023 RID: 36899
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_New_Void_PointerEventData_5;

	// Token: 0x04009024 RID: 36900
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Boolean_PointerEventData_1;

	// Token: 0x04009025 RID: 36901
	private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Virtual_New_Void_PointerEventData_Camera_3;

	// Token: 0x04009026 RID: 36902
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_1;

	// Token: 0x04009027 RID: 36903
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_New_Void_PointerEventData_6;

	// Token: 0x04009028 RID: 36904
	private static readonly IntPtr NativeMethodInfoPtr_Rebuild_Public_Virtual_Final_New_Void_CanvasUpdate_3;

	// Token: 0x04009029 RID: 36905
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Boolean_PointerEventData_2;

	// Token: 0x0400902A RID: 36906
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_5;

	// Token: 0x0400902B RID: 36907
	private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Virtual_New_Void_PointerEventData_Camera_4;

	// Token: 0x0400902C RID: 36908
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	// Token: 0x0400902D RID: 36909
	private static readonly IntPtr NativeMethodInfoPtr_OnMove_Public_Virtual_Void_AxisEventData_0;

	// Token: 0x0400902E RID: 36910
	private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Virtual_New_Void_PointerEventData_Camera_5;

	// Token: 0x0400902F RID: 36911
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_CanvasUpdate_2;

	// Token: 0x04009030 RID: 36912
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_New_Void_PointerEventData_7;

	// Token: 0x04009031 RID: 36913
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_2;

	// Token: 0x04009032 RID: 36914
	private static readonly IntPtr NativeMethodInfoPtr_OnPointerUp_Public_Virtual_Void_PointerEventData_0;

	// Token: 0x04009033 RID: 36915
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_3;

	// Token: 0x04009034 RID: 36916
	private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UI_ICanvasElement_get_transform_Private_Virtual_Final_New_Transform_1;

	// Token: 0x04009035 RID: 36917
	private static readonly IntPtr NativeMethodInfoPtr_OnPointerDown_Public_Virtual_Void_PointerEventData_0;

	// Token: 0x04009036 RID: 36918
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_4;

	// Token: 0x04009037 RID: 36919
	private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Virtual_New_Void_PointerEventData_Camera_6;

	// Token: 0x04009038 RID: 36920
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Boolean_PointerEventData_PDM_2;
}
