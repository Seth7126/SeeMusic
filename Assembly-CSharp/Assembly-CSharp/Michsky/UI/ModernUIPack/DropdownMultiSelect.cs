using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Michsky.UI.ModernUIPack
{
	// Token: 0x02000115 RID: 277
	public class DropdownMultiSelect : MonoBehaviour
	{
		// Token: 0x06003424 RID: 13348 RVA: 0x00118184 File Offset: 0x00116384
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 126543, XrefRangeEnd = 126568, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_PDM_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownMultiSelect.NativeMethodInfoPtr_Method_Private_Void_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003425 RID: 13349 RVA: 0x001181C8 File Offset: 0x001163C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 126568, XrefRangeEnd = 126581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DropdownMultiSelect()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownMultiSelect.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003426 RID: 13350 RVA: 0x00118214 File Offset: 0x00116414
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 126581, XrefRangeEnd = 126619, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003427 RID: 13351 RVA: 0x00118258 File Offset: 0x00116458
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 126619, XrefRangeEnd = 126626, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Boolean_PDM_0(bool param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003428 RID: 13352 RVA: 0x001182AC File Offset: 0x001164AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 126626, XrefRangeEnd = 126630, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PointerEventData_PDM_0(PointerEventData param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_PointerEventData_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003429 RID: 13353 RVA: 0x00118308 File Offset: 0x00116508
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 126630, XrefRangeEnd = 126655, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_PDM_1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownMultiSelect.NativeMethodInfoPtr_Method_Private_Void_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600342A RID: 13354 RVA: 0x0011834C File Offset: 0x0011654C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 126762, RefRangeEnd = 126767, XrefRangeStart = 126655, XrefRangeEnd = 126762, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetupDropdown()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownMultiSelect.NativeMethodInfoPtr_SetupDropdown_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600342B RID: 13355 RVA: 0x00118390 File Offset: 0x00116590
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 126809, RefRangeEnd = 126813, XrefRangeStart = 126767, XrefRangeEnd = 126809, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600342C RID: 13356 RVA: 0x001183D4 File Offset: 0x001165D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 126813, XrefRangeEnd = 126817, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_2()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600342D RID: 13357 RVA: 0x00118418 File Offset: 0x00116618
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 126817, XrefRangeEnd = 126818, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_String_0(string param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600342E RID: 13358 RVA: 0x00118474 File Offset: 0x00116674
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 126818, XrefRangeEnd = 126827, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Boolean_PDM_1(bool param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600342F RID: 13359 RVA: 0x001184C8 File Offset: 0x001166C8
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 126931, RefRangeEnd = 126936, XrefRangeStart = 126827, XrefRangeEnd = 126931, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_3()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003430 RID: 13360 RVA: 0x0011850C File Offset: 0x0011670C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 126978, RefRangeEnd = 126979, XrefRangeStart = 126936, XrefRangeEnd = 126978, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_4()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003431 RID: 13361 RVA: 0x00118550 File Offset: 0x00116750
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 126979, XrefRangeEnd = 126989, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_5()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003432 RID: 13362 RVA: 0x00118594 File Offset: 0x00116794
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 126989, XrefRangeEnd = 126993, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_6()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_PDM_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003433 RID: 13363 RVA: 0x001185D8 File Offset: 0x001167D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_String_1(string param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_String_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003434 RID: 13364 RVA: 0x00118634 File Offset: 0x00116834
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 126993, XrefRangeEnd = 126997, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PointerEventData_PDM_1(PointerEventData param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_PointerEventData_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003435 RID: 13365 RVA: 0x00118690 File Offset: 0x00116890
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetItemTitle(string param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownMultiSelect.NativeMethodInfoPtr_SetItemTitle_Public_Void_String_9, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003436 RID: 13366 RVA: 0x001186EC File Offset: 0x001168EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 126997, XrefRangeEnd = 127004, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Boolean_PDM_2(bool param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003437 RID: 13367 RVA: 0x00118740 File Offset: 0x00116940
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 127004, XrefRangeEnd = 127008, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PointerEventData_PDM_2(PointerEventData param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_PointerEventData_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003438 RID: 13368 RVA: 0x0011879C File Offset: 0x0011699C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 127008, XrefRangeEnd = 127012, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_7()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_PDM_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003439 RID: 13369 RVA: 0x001187E0 File Offset: 0x001169E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 127012, XrefRangeEnd = 127019, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Boolean_PDM_3(bool param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600343A RID: 13370 RVA: 0x00118834 File Offset: 0x00116A34
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 127019, XrefRangeEnd = 127029, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_8()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_PDM_8, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600343B RID: 13371 RVA: 0x00118878 File Offset: 0x00116A78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 127029, XrefRangeEnd = 127033, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PointerEventData_PDM_3(PointerEventData param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_PointerEventData_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600343C RID: 13372 RVA: 0x001188D4 File Offset: 0x00116AD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 127033, XrefRangeEnd = 127058, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownMultiSelect.NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600343D RID: 13373 RVA: 0x00118918 File Offset: 0x00116B18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 127058, XrefRangeEnd = 127063, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateValues()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownMultiSelect.NativeMethodInfoPtr_UpdateValues_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600343E RID: 13374 RVA: 0x0011895C File Offset: 0x00116B5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 127063, XrefRangeEnd = 127073, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_9()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_PDM_9, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600343F RID: 13375 RVA: 0x001189A0 File Offset: 0x00116BA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 127073, XrefRangeEnd = 127098, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_PDM_2()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownMultiSelect.NativeMethodInfoPtr_Method_Private_Void_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003440 RID: 13376 RVA: 0x001189E4 File Offset: 0x00116BE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 127098, XrefRangeEnd = 127123, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_PDM_3()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownMultiSelect.NativeMethodInfoPtr_Method_Private_Void_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003441 RID: 13377 RVA: 0x00118A28 File Offset: 0x00116C28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_String_2(string param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_String_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003442 RID: 13378 RVA: 0x00118A84 File Offset: 0x00116C84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_String_3(string param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_String_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003443 RID: 13379 RVA: 0x00118AE0 File Offset: 0x00116CE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 127123, XrefRangeEnd = 127148, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_PDM_4()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownMultiSelect.NativeMethodInfoPtr_Method_Private_Void_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003444 RID: 13380 RVA: 0x00118B24 File Offset: 0x00116D24
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Boolean_0(bool param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003445 RID: 13381 RVA: 0x00118B78 File Offset: 0x00116D78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_String_4(string param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_String_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003446 RID: 13382 RVA: 0x00118BD4 File Offset: 0x00116DD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 127148, XrefRangeEnd = 127173, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_PDM_5()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownMultiSelect.NativeMethodInfoPtr_Method_Private_Void_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003447 RID: 13383 RVA: 0x00118C18 File Offset: 0x00116E18
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 127208, RefRangeEnd = 127211, XrefRangeStart = 127173, XrefRangeEnd = 127208, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Animate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownMultiSelect.NativeMethodInfoPtr_Animate_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003448 RID: 13384 RVA: 0x00118C5C File Offset: 0x00116E5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 127211, XrefRangeEnd = 127221, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_10()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_PDM_10, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003449 RID: 13385 RVA: 0x00118CA0 File Offset: 0x00116EA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 127221, XrefRangeEnd = 127230, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Boolean_PDM_4(bool param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600344A RID: 13386 RVA: 0x00118CF4 File Offset: 0x00116EF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 127230, XrefRangeEnd = 127234, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_11()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_PDM_11, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600344B RID: 13387 RVA: 0x00118D38 File Offset: 0x00116F38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 127234, XrefRangeEnd = 127238, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_12()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_PDM_12, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600344C RID: 13388 RVA: 0x00118D7C File Offset: 0x00116F7C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 127342, RefRangeEnd = 127343, XrefRangeStart = 127238, XrefRangeEnd = 127342, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_13()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_PDM_13, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600344D RID: 13389 RVA: 0x00118DC0 File Offset: 0x00116FC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_String_5(string param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_String_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600344E RID: 13390 RVA: 0x00118E1C File Offset: 0x0011701C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 127446, RefRangeEnd = 127449, XrefRangeStart = 127343, XrefRangeEnd = 127446, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_14()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_PDM_14, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600344F RID: 13391 RVA: 0x00118E60 File Offset: 0x00117060
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 127449, XrefRangeEnd = 127453, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnPointerExit(PointerEventData param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownMultiSelect.NativeMethodInfoPtr_OnPointerExit_Public_Void_PointerEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003450 RID: 13392 RVA: 0x00118EBC File Offset: 0x001170BC
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateToggle(bool param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownMultiSelect.NativeMethodInfoPtr_UpdateToggle_Public_Void_Boolean_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003451 RID: 13393 RVA: 0x00118F10 File Offset: 0x00117110
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 127453, XrefRangeEnd = 127460, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Boolean_PDM_5(bool param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003452 RID: 13394 RVA: 0x00118F64 File Offset: 0x00117164
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_String_6(string param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_String_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003453 RID: 13395 RVA: 0x00118FC0 File Offset: 0x001171C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 127460, XrefRangeEnd = 127467, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Boolean_PDM_6(bool param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003454 RID: 13396 RVA: 0x00119014 File Offset: 0x00117214
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 127467, XrefRangeEnd = 127471, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PointerEventData_PDM_4(PointerEventData param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_PointerEventData_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003455 RID: 13397 RVA: 0x00119070 File Offset: 0x00117270
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 127471, XrefRangeEnd = 127475, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_15()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_PDM_15, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003456 RID: 13398 RVA: 0x001190B4 File Offset: 0x001172B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PointerEventData_PDM_5(PointerEventData param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_PointerEventData_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003457 RID: 13399 RVA: 0x00119110 File Offset: 0x00117310
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 127475, XrefRangeEnd = 127485, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CreateNewItem()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownMultiSelect.NativeMethodInfoPtr_CreateNewItem_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003458 RID: 13400 RVA: 0x00119154 File Offset: 0x00117354
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 127485, XrefRangeEnd = 127492, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Boolean_PDM_7(bool param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003459 RID: 13401 RVA: 0x001191A8 File Offset: 0x001173A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 127492, XrefRangeEnd = 127501, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Boolean_PDM_8(bool param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_8, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600345A RID: 13402 RVA: 0x001191FC File Offset: 0x001173FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 127501, XrefRangeEnd = 127507, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SaveToggle(bool param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownMultiSelect.NativeMethodInfoPtr_SaveToggle_Public_Void_Boolean_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600345B RID: 13403 RVA: 0x00119250 File Offset: 0x00117450
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 127507, XrefRangeEnd = 127517, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_16()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_PDM_16, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600345C RID: 13404 RVA: 0x00119294 File Offset: 0x00117494
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_String_7(string param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_String_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600345D RID: 13405 RVA: 0x001192F0 File Offset: 0x001174F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_String_8(string param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_String_8, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600345E RID: 13406 RVA: 0x0011934C File Offset: 0x0011754C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 127517, XrefRangeEnd = 127521, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PointerEventData_PDM_6(PointerEventData param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_PointerEventData_PDM_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600345F RID: 13407 RVA: 0x001193A8 File Offset: 0x001175A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 127521, XrefRangeEnd = 127531, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_17()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_PDM_17, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003460 RID: 13408 RVA: 0x001193EC File Offset: 0x001175EC
		// Note: this type is marked as 'beforefieldinit'.
		static DropdownMultiSelect()
		{
			Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "Michsky.UI.ModernUIPack", "DropdownMultiSelect");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr);
			DropdownMultiSelect.NativeFieldInfoPtr_triggerObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, "triggerObject");
			DropdownMultiSelect.NativeFieldInfoPtr_itemParent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, "itemParent");
			DropdownMultiSelect.NativeFieldInfoPtr_itemObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, "itemObject");
			DropdownMultiSelect.NativeFieldInfoPtr_scrollbar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, "scrollbar");
			DropdownMultiSelect.NativeFieldInfoPtr_field_Private_VerticalLayoutGroup_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, "FMANIFJHFOE");
			DropdownMultiSelect.NativeFieldInfoPtr_field_Private_Transform_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, "KABIBFFBLKH");
			DropdownMultiSelect.NativeFieldInfoPtr_listParent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, "listParent");
			DropdownMultiSelect.NativeFieldInfoPtr_enableIcon = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, "enableIcon");
			DropdownMultiSelect.NativeFieldInfoPtr_enableTrigger = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, "enableTrigger");
			DropdownMultiSelect.NativeFieldInfoPtr_enableScrollbar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, "enableScrollbar");
			DropdownMultiSelect.NativeFieldInfoPtr_setHighPriorty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, "setHighPriorty");
			DropdownMultiSelect.NativeFieldInfoPtr_outOnPointerExit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, "outOnPointerExit");
			DropdownMultiSelect.NativeFieldInfoPtr_isListItem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, "isListItem");
			DropdownMultiSelect.NativeFieldInfoPtr_animationType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, "animationType");
			DropdownMultiSelect.NativeFieldInfoPtr_saveSelected = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, "saveSelected");
			DropdownMultiSelect.NativeFieldInfoPtr_invokeAtStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, "invokeAtStart");
			DropdownMultiSelect.NativeFieldInfoPtr_toggleTag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, "toggleTag");
			DropdownMultiSelect.NativeFieldInfoPtr_dropdownItems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, "dropdownItems");
			DropdownMultiSelect.NativeFieldInfoPtr_field_Private_Animator_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, "PHFCGCOJBJJ");
			DropdownMultiSelect.NativeFieldInfoPtr_field_Private_TextMeshProUGUI_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, "NBMBCNDOOCL");
			DropdownMultiSelect.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, "IHLFPCODFOM");
			DropdownMultiSelect.NativeFieldInfoPtr_field_Private_String_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, "DJECGNAFIPK");
			DropdownMultiSelect.NativeFieldInfoPtr_field_Private_Sprite_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, "PMGNOMCNPNC");
			DropdownMultiSelect.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, "MDDDIIFHGKK");
			DropdownMultiSelect.NativeFieldInfoPtr_iHelper = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, "iHelper");
			DropdownMultiSelect.NativeFieldInfoPtr_siblingIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, "siblingIndex");
			DropdownMultiSelect.NativeMethodInfoPtr_Method_Private_Void_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, 100671536);
			DropdownMultiSelect.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, 100671537);
			DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, 100671538);
			DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, 100671539);
			DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_PointerEventData_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, 100671540);
			DropdownMultiSelect.NativeMethodInfoPtr_Method_Private_Void_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, 100671541);
			DropdownMultiSelect.NativeMethodInfoPtr_SetupDropdown_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, 100671542);
			DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, 100671543);
			DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, 100671544);
			DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, 100671545);
			DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, 100671546);
			DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, 100671547);
			DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, 100671548);
			DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, 100671549);
			DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, 100671550);
			DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_String_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, 100671551);
			DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_PointerEventData_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, 100671552);
			DropdownMultiSelect.NativeMethodInfoPtr_SetItemTitle_Public_Void_String_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, 100671553);
			DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, 100671554);
			DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_PointerEventData_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, 100671555);
			DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, 100671556);
			DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, 100671557);
			DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_PDM_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, 100671558);
			DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_PointerEventData_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, 100671559);
			DropdownMultiSelect.NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, 100671560);
			DropdownMultiSelect.NativeMethodInfoPtr_UpdateValues_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, 100671561);
			DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_PDM_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, 100671562);
			DropdownMultiSelect.NativeMethodInfoPtr_Method_Private_Void_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, 100671563);
			DropdownMultiSelect.NativeMethodInfoPtr_Method_Private_Void_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, 100671564);
			DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_String_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, 100671565);
			DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_String_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, 100671566);
			DropdownMultiSelect.NativeMethodInfoPtr_Method_Private_Void_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, 100671567);
			DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, 100671568);
			DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_String_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, 100671569);
			DropdownMultiSelect.NativeMethodInfoPtr_Method_Private_Void_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, 100671570);
			DropdownMultiSelect.NativeMethodInfoPtr_Animate_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, 100671571);
			DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_PDM_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, 100671572);
			DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, 100671573);
			DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_PDM_11 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, 100671574);
			DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_PDM_12 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, 100671575);
			DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_PDM_13 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, 100671576);
			DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_String_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, 100671577);
			DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_PDM_14 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, 100671578);
			DropdownMultiSelect.NativeMethodInfoPtr_OnPointerExit_Public_Void_PointerEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, 100671579);
			DropdownMultiSelect.NativeMethodInfoPtr_UpdateToggle_Public_Void_Boolean_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, 100671580);
			DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, 100671581);
			DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_String_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, 100671582);
			DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, 100671583);
			DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_PointerEventData_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, 100671584);
			DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_PDM_15 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, 100671585);
			DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_PointerEventData_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, 100671586);
			DropdownMultiSelect.NativeMethodInfoPtr_CreateNewItem_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, 100671587);
			DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, 100671588);
			DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, 100671589);
			DropdownMultiSelect.NativeMethodInfoPtr_SaveToggle_Public_Void_Boolean_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, 100671590);
			DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_PDM_16 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, 100671591);
			DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_String_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, 100671592);
			DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_String_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, 100671593);
			DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_PointerEventData_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, 100671594);
			DropdownMultiSelect.NativeMethodInfoPtr_Method_Public_Void_PDM_17 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, 100671595);
		}

		// Token: 0x06003461 RID: 13409 RVA: 0x000057FC File Offset: 0x000039FC
		public DropdownMultiSelect(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000A76 RID: 2678
		// (get) Token: 0x06003462 RID: 13410 RVA: 0x00119AD4 File Offset: 0x00117CD4
		// (set) Token: 0x06003463 RID: 13411 RVA: 0x00119B08 File Offset: 0x00117D08
		public unsafe GameObject triggerObject
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMultiSelect.NativeFieldInfoPtr_triggerObject);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMultiSelect.NativeFieldInfoPtr_triggerObject), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A77 RID: 2679
		// (get) Token: 0x06003464 RID: 13412 RVA: 0x00119B30 File Offset: 0x00117D30
		// (set) Token: 0x06003465 RID: 13413 RVA: 0x00119B64 File Offset: 0x00117D64
		public unsafe Transform itemParent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMultiSelect.NativeFieldInfoPtr_itemParent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMultiSelect.NativeFieldInfoPtr_itemParent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A78 RID: 2680
		// (get) Token: 0x06003466 RID: 13414 RVA: 0x00119B8C File Offset: 0x00117D8C
		// (set) Token: 0x06003467 RID: 13415 RVA: 0x00119BC0 File Offset: 0x00117DC0
		public unsafe GameObject itemObject
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMultiSelect.NativeFieldInfoPtr_itemObject);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMultiSelect.NativeFieldInfoPtr_itemObject), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A79 RID: 2681
		// (get) Token: 0x06003468 RID: 13416 RVA: 0x00119BE8 File Offset: 0x00117DE8
		// (set) Token: 0x06003469 RID: 13417 RVA: 0x00119C1C File Offset: 0x00117E1C
		public unsafe GameObject scrollbar
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMultiSelect.NativeFieldInfoPtr_scrollbar);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMultiSelect.NativeFieldInfoPtr_scrollbar), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A7A RID: 2682
		// (get) Token: 0x0600346A RID: 13418 RVA: 0x00119C44 File Offset: 0x00117E44
		// (set) Token: 0x0600346B RID: 13419 RVA: 0x00119C78 File Offset: 0x00117E78
		public unsafe VerticalLayoutGroup field_Private_VerticalLayoutGroup_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMultiSelect.NativeFieldInfoPtr_field_Private_VerticalLayoutGroup_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VerticalLayoutGroup>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMultiSelect.NativeFieldInfoPtr_field_Private_VerticalLayoutGroup_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A7B RID: 2683
		// (get) Token: 0x0600346C RID: 13420 RVA: 0x00119CA0 File Offset: 0x00117EA0
		// (set) Token: 0x0600346D RID: 13421 RVA: 0x00119CD4 File Offset: 0x00117ED4
		public unsafe Transform field_Private_Transform_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMultiSelect.NativeFieldInfoPtr_field_Private_Transform_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMultiSelect.NativeFieldInfoPtr_field_Private_Transform_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A7C RID: 2684
		// (get) Token: 0x0600346E RID: 13422 RVA: 0x00119CFC File Offset: 0x00117EFC
		// (set) Token: 0x0600346F RID: 13423 RVA: 0x00119D30 File Offset: 0x00117F30
		public unsafe Transform listParent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMultiSelect.NativeFieldInfoPtr_listParent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMultiSelect.NativeFieldInfoPtr_listParent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A7D RID: 2685
		// (get) Token: 0x06003470 RID: 13424 RVA: 0x00119D58 File Offset: 0x00117F58
		// (set) Token: 0x06003471 RID: 13425 RVA: 0x00119D80 File Offset: 0x00117F80
		public unsafe bool enableIcon
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMultiSelect.NativeFieldInfoPtr_enableIcon);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMultiSelect.NativeFieldInfoPtr_enableIcon)) = value;
			}
		}

		// Token: 0x17000A7E RID: 2686
		// (get) Token: 0x06003472 RID: 13426 RVA: 0x00119DA4 File Offset: 0x00117FA4
		// (set) Token: 0x06003473 RID: 13427 RVA: 0x00119DCC File Offset: 0x00117FCC
		public unsafe bool enableTrigger
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMultiSelect.NativeFieldInfoPtr_enableTrigger);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMultiSelect.NativeFieldInfoPtr_enableTrigger)) = value;
			}
		}

		// Token: 0x17000A7F RID: 2687
		// (get) Token: 0x06003474 RID: 13428 RVA: 0x00119DF0 File Offset: 0x00117FF0
		// (set) Token: 0x06003475 RID: 13429 RVA: 0x00119E18 File Offset: 0x00118018
		public unsafe bool enableScrollbar
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMultiSelect.NativeFieldInfoPtr_enableScrollbar);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMultiSelect.NativeFieldInfoPtr_enableScrollbar)) = value;
			}
		}

		// Token: 0x17000A80 RID: 2688
		// (get) Token: 0x06003476 RID: 13430 RVA: 0x00119E3C File Offset: 0x0011803C
		// (set) Token: 0x06003477 RID: 13431 RVA: 0x00119E64 File Offset: 0x00118064
		public unsafe bool setHighPriorty
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMultiSelect.NativeFieldInfoPtr_setHighPriorty);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMultiSelect.NativeFieldInfoPtr_setHighPriorty)) = value;
			}
		}

		// Token: 0x17000A81 RID: 2689
		// (get) Token: 0x06003478 RID: 13432 RVA: 0x00119E88 File Offset: 0x00118088
		// (set) Token: 0x06003479 RID: 13433 RVA: 0x00119EB0 File Offset: 0x001180B0
		public unsafe bool outOnPointerExit
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMultiSelect.NativeFieldInfoPtr_outOnPointerExit);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMultiSelect.NativeFieldInfoPtr_outOnPointerExit)) = value;
			}
		}

		// Token: 0x17000A82 RID: 2690
		// (get) Token: 0x0600347A RID: 13434 RVA: 0x00119ED4 File Offset: 0x001180D4
		// (set) Token: 0x0600347B RID: 13435 RVA: 0x00119EFC File Offset: 0x001180FC
		public unsafe bool isListItem
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMultiSelect.NativeFieldInfoPtr_isListItem);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMultiSelect.NativeFieldInfoPtr_isListItem)) = value;
			}
		}

		// Token: 0x17000A83 RID: 2691
		// (get) Token: 0x0600347C RID: 13436 RVA: 0x00119F20 File Offset: 0x00118120
		// (set) Token: 0x0600347D RID: 13437 RVA: 0x00119F48 File Offset: 0x00118148
		public unsafe DropdownMultiSelect.EnumNPublicSealedvaFASLST4vUnique animationType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMultiSelect.NativeFieldInfoPtr_animationType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMultiSelect.NativeFieldInfoPtr_animationType)) = value;
			}
		}

		// Token: 0x17000A84 RID: 2692
		// (get) Token: 0x0600347E RID: 13438 RVA: 0x00119F6C File Offset: 0x0011816C
		// (set) Token: 0x0600347F RID: 13439 RVA: 0x00119F94 File Offset: 0x00118194
		public unsafe bool saveSelected
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMultiSelect.NativeFieldInfoPtr_saveSelected);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMultiSelect.NativeFieldInfoPtr_saveSelected)) = value;
			}
		}

		// Token: 0x17000A85 RID: 2693
		// (get) Token: 0x06003480 RID: 13440 RVA: 0x00119FB8 File Offset: 0x001181B8
		// (set) Token: 0x06003481 RID: 13441 RVA: 0x00119FE0 File Offset: 0x001181E0
		public unsafe bool invokeAtStart
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMultiSelect.NativeFieldInfoPtr_invokeAtStart);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMultiSelect.NativeFieldInfoPtr_invokeAtStart)) = value;
			}
		}

		// Token: 0x17000A86 RID: 2694
		// (get) Token: 0x06003482 RID: 13442 RVA: 0x0011A004 File Offset: 0x00118204
		// (set) Token: 0x06003483 RID: 13443 RVA: 0x0011A02D File Offset: 0x0011822D
		public unsafe string toggleTag
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMultiSelect.NativeFieldInfoPtr_toggleTag);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMultiSelect.NativeFieldInfoPtr_toggleTag), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000A87 RID: 2695
		// (get) Token: 0x06003484 RID: 13444 RVA: 0x0011A054 File Offset: 0x00118254
		// (set) Token: 0x06003485 RID: 13445 RVA: 0x0011A088 File Offset: 0x00118288
		public unsafe List<DropdownMultiSelect.Item> dropdownItems
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMultiSelect.NativeFieldInfoPtr_dropdownItems);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<DropdownMultiSelect.Item>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMultiSelect.NativeFieldInfoPtr_dropdownItems), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A88 RID: 2696
		// (get) Token: 0x06003486 RID: 13446 RVA: 0x0011A0B0 File Offset: 0x001182B0
		// (set) Token: 0x06003487 RID: 13447 RVA: 0x0011A0E4 File Offset: 0x001182E4
		public unsafe Animator field_Private_Animator_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMultiSelect.NativeFieldInfoPtr_field_Private_Animator_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Animator>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMultiSelect.NativeFieldInfoPtr_field_Private_Animator_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A89 RID: 2697
		// (get) Token: 0x06003488 RID: 13448 RVA: 0x0011A10C File Offset: 0x0011830C
		// (set) Token: 0x06003489 RID: 13449 RVA: 0x0011A140 File Offset: 0x00118340
		public unsafe TextMeshProUGUI field_Private_TextMeshProUGUI_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMultiSelect.NativeFieldInfoPtr_field_Private_TextMeshProUGUI_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMultiSelect.NativeFieldInfoPtr_field_Private_TextMeshProUGUI_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A8A RID: 2698
		// (get) Token: 0x0600348A RID: 13450 RVA: 0x0011A168 File Offset: 0x00118368
		// (set) Token: 0x0600348B RID: 13451 RVA: 0x0011A191 File Offset: 0x00118391
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMultiSelect.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMultiSelect.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000A8B RID: 2699
		// (get) Token: 0x0600348C RID: 13452 RVA: 0x0011A1B8 File Offset: 0x001183B8
		// (set) Token: 0x0600348D RID: 13453 RVA: 0x0011A1E1 File Offset: 0x001183E1
		public unsafe string field_Private_String_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMultiSelect.NativeFieldInfoPtr_field_Private_String_1);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMultiSelect.NativeFieldInfoPtr_field_Private_String_1), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000A8C RID: 2700
		// (get) Token: 0x0600348E RID: 13454 RVA: 0x0011A208 File Offset: 0x00118408
		// (set) Token: 0x0600348F RID: 13455 RVA: 0x0011A23C File Offset: 0x0011843C
		public unsafe Sprite field_Private_Sprite_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMultiSelect.NativeFieldInfoPtr_field_Private_Sprite_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMultiSelect.NativeFieldInfoPtr_field_Private_Sprite_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A8D RID: 2701
		// (get) Token: 0x06003490 RID: 13456 RVA: 0x0011A264 File Offset: 0x00118464
		// (set) Token: 0x06003491 RID: 13457 RVA: 0x0011A28C File Offset: 0x0011848C
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMultiSelect.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMultiSelect.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x17000A8E RID: 2702
		// (get) Token: 0x06003492 RID: 13458 RVA: 0x0011A2B0 File Offset: 0x001184B0
		// (set) Token: 0x06003493 RID: 13459 RVA: 0x0011A2D8 File Offset: 0x001184D8
		public unsafe int iHelper
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMultiSelect.NativeFieldInfoPtr_iHelper);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMultiSelect.NativeFieldInfoPtr_iHelper)) = value;
			}
		}

		// Token: 0x17000A8F RID: 2703
		// (get) Token: 0x06003494 RID: 13460 RVA: 0x0011A2FC File Offset: 0x001184FC
		// (set) Token: 0x06003495 RID: 13461 RVA: 0x0011A324 File Offset: 0x00118524
		public unsafe int siblingIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMultiSelect.NativeFieldInfoPtr_siblingIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMultiSelect.NativeFieldInfoPtr_siblingIndex)) = value;
			}
		}

		// Token: 0x04002A38 RID: 10808
		private static readonly IntPtr NativeFieldInfoPtr_triggerObject;

		// Token: 0x04002A39 RID: 10809
		private static readonly IntPtr NativeFieldInfoPtr_itemParent;

		// Token: 0x04002A3A RID: 10810
		private static readonly IntPtr NativeFieldInfoPtr_itemObject;

		// Token: 0x04002A3B RID: 10811
		private static readonly IntPtr NativeFieldInfoPtr_scrollbar;

		// Token: 0x04002A3C RID: 10812
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_VerticalLayoutGroup_0;

		// Token: 0x04002A3D RID: 10813
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Transform_0;

		// Token: 0x04002A3E RID: 10814
		private static readonly IntPtr NativeFieldInfoPtr_listParent;

		// Token: 0x04002A3F RID: 10815
		private static readonly IntPtr NativeFieldInfoPtr_enableIcon;

		// Token: 0x04002A40 RID: 10816
		private static readonly IntPtr NativeFieldInfoPtr_enableTrigger;

		// Token: 0x04002A41 RID: 10817
		private static readonly IntPtr NativeFieldInfoPtr_enableScrollbar;

		// Token: 0x04002A42 RID: 10818
		private static readonly IntPtr NativeFieldInfoPtr_setHighPriorty;

		// Token: 0x04002A43 RID: 10819
		private static readonly IntPtr NativeFieldInfoPtr_outOnPointerExit;

		// Token: 0x04002A44 RID: 10820
		private static readonly IntPtr NativeFieldInfoPtr_isListItem;

		// Token: 0x04002A45 RID: 10821
		private static readonly IntPtr NativeFieldInfoPtr_animationType;

		// Token: 0x04002A46 RID: 10822
		private static readonly IntPtr NativeFieldInfoPtr_saveSelected;

		// Token: 0x04002A47 RID: 10823
		private static readonly IntPtr NativeFieldInfoPtr_invokeAtStart;

		// Token: 0x04002A48 RID: 10824
		private static readonly IntPtr NativeFieldInfoPtr_toggleTag;

		// Token: 0x04002A49 RID: 10825
		private static readonly IntPtr NativeFieldInfoPtr_dropdownItems;

		// Token: 0x04002A4A RID: 10826
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Animator_0;

		// Token: 0x04002A4B RID: 10827
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_TextMeshProUGUI_0;

		// Token: 0x04002A4C RID: 10828
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x04002A4D RID: 10829
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_1;

		// Token: 0x04002A4E RID: 10830
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Sprite_0;

		// Token: 0x04002A4F RID: 10831
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x04002A50 RID: 10832
		private static readonly IntPtr NativeFieldInfoPtr_iHelper;

		// Token: 0x04002A51 RID: 10833
		private static readonly IntPtr NativeFieldInfoPtr_siblingIndex;

		// Token: 0x04002A52 RID: 10834
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_0;

		// Token: 0x04002A53 RID: 10835
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04002A54 RID: 10836
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_0;

		// Token: 0x04002A55 RID: 10837
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_0;

		// Token: 0x04002A56 RID: 10838
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PointerEventData_PDM_0;

		// Token: 0x04002A57 RID: 10839
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_1;

		// Token: 0x04002A58 RID: 10840
		private static readonly IntPtr NativeMethodInfoPtr_SetupDropdown_Public_Void_0;

		// Token: 0x04002A59 RID: 10841
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_1;

		// Token: 0x04002A5A RID: 10842
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_2;

		// Token: 0x04002A5B RID: 10843
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_0;

		// Token: 0x04002A5C RID: 10844
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_1;

		// Token: 0x04002A5D RID: 10845
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_3;

		// Token: 0x04002A5E RID: 10846
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_4;

		// Token: 0x04002A5F RID: 10847
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_5;

		// Token: 0x04002A60 RID: 10848
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_6;

		// Token: 0x04002A61 RID: 10849
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_1;

		// Token: 0x04002A62 RID: 10850
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PointerEventData_PDM_1;

		// Token: 0x04002A63 RID: 10851
		private static readonly IntPtr NativeMethodInfoPtr_SetItemTitle_Public_Void_String_9;

		// Token: 0x04002A64 RID: 10852
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_2;

		// Token: 0x04002A65 RID: 10853
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PointerEventData_PDM_2;

		// Token: 0x04002A66 RID: 10854
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_7;

		// Token: 0x04002A67 RID: 10855
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_3;

		// Token: 0x04002A68 RID: 10856
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_8;

		// Token: 0x04002A69 RID: 10857
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PointerEventData_PDM_3;

		// Token: 0x04002A6A RID: 10858
		private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

		// Token: 0x04002A6B RID: 10859
		private static readonly IntPtr NativeMethodInfoPtr_UpdateValues_Public_Void_0;

		// Token: 0x04002A6C RID: 10860
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_9;

		// Token: 0x04002A6D RID: 10861
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_2;

		// Token: 0x04002A6E RID: 10862
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_3;

		// Token: 0x04002A6F RID: 10863
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_2;

		// Token: 0x04002A70 RID: 10864
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_3;

		// Token: 0x04002A71 RID: 10865
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_4;

		// Token: 0x04002A72 RID: 10866
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Boolean_0;

		// Token: 0x04002A73 RID: 10867
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_4;

		// Token: 0x04002A74 RID: 10868
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_5;

		// Token: 0x04002A75 RID: 10869
		private static readonly IntPtr NativeMethodInfoPtr_Animate_Public_Void_0;

		// Token: 0x04002A76 RID: 10870
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_10;

		// Token: 0x04002A77 RID: 10871
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_4;

		// Token: 0x04002A78 RID: 10872
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_11;

		// Token: 0x04002A79 RID: 10873
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_12;

		// Token: 0x04002A7A RID: 10874
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_13;

		// Token: 0x04002A7B RID: 10875
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_5;

		// Token: 0x04002A7C RID: 10876
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_14;

		// Token: 0x04002A7D RID: 10877
		private static readonly IntPtr NativeMethodInfoPtr_OnPointerExit_Public_Void_PointerEventData_0;

		// Token: 0x04002A7E RID: 10878
		private static readonly IntPtr NativeMethodInfoPtr_UpdateToggle_Public_Void_Boolean_1;

		// Token: 0x04002A7F RID: 10879
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_5;

		// Token: 0x04002A80 RID: 10880
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_6;

		// Token: 0x04002A81 RID: 10881
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_6;

		// Token: 0x04002A82 RID: 10882
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PointerEventData_PDM_4;

		// Token: 0x04002A83 RID: 10883
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_15;

		// Token: 0x04002A84 RID: 10884
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PointerEventData_PDM_5;

		// Token: 0x04002A85 RID: 10885
		private static readonly IntPtr NativeMethodInfoPtr_CreateNewItem_Public_Void_0;

		// Token: 0x04002A86 RID: 10886
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_7;

		// Token: 0x04002A87 RID: 10887
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_8;

		// Token: 0x04002A88 RID: 10888
		private static readonly IntPtr NativeMethodInfoPtr_SaveToggle_Public_Void_Boolean_1;

		// Token: 0x04002A89 RID: 10889
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_16;

		// Token: 0x04002A8A RID: 10890
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_7;

		// Token: 0x04002A8B RID: 10891
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_8;

		// Token: 0x04002A8C RID: 10892
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PointerEventData_PDM_6;

		// Token: 0x04002A8D RID: 10893
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_17;

		// Token: 0x02000116 RID: 278
		[Serializable]
		public class ToggleEvent : UnityEvent<bool>
		{
			// Token: 0x06003496 RID: 13462 RVA: 0x0011A348 File Offset: 0x00118548
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 126528, XrefRangeEnd = 126531, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ToggleEvent()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DropdownMultiSelect.ToggleEvent>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownMultiSelect.ToggleEvent.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06003497 RID: 13463 RVA: 0x0011A393 File Offset: 0x00118593
			// Note: this type is marked as 'beforefieldinit'.
			static ToggleEvent()
			{
				Il2CppClassPointerStore<DropdownMultiSelect.ToggleEvent>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, "ToggleEvent");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DropdownMultiSelect.ToggleEvent>.NativeClassPtr);
				DropdownMultiSelect.ToggleEvent.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownMultiSelect.ToggleEvent>.NativeClassPtr, 100671596);
			}

			// Token: 0x06003498 RID: 13464 RVA: 0x0011A3C7 File Offset: 0x001185C7
			public ToggleEvent(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04002A8E RID: 10894
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000117 RID: 279
		[ObfuscatedName("Michsky.UI.ModernUIPack.DropdownMultiSelect/EDFEPPHKKGF")]
		public enum EnumNPublicSealedvaFASLST4vUnique
		{
			// Token: 0x04002A90 RID: 10896
			EnumValue0,
			// Token: 0x04002A91 RID: 10897
			EnumValue1,
			// Token: 0x04002A92 RID: 10898
			EnumValue2
		}

		// Token: 0x02000118 RID: 280
		[Serializable]
		public class Item : global::Il2CppSystem.Object
		{
			// Token: 0x06003499 RID: 13465 RVA: 0x0011A3D0 File Offset: 0x001185D0
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 126536, RefRangeEnd = 126543, XrefRangeStart = 126531, XrefRangeEnd = 126536, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Item()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DropdownMultiSelect.Item>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownMultiSelect.Item.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600349A RID: 13466 RVA: 0x0011A41C File Offset: 0x0011861C
			// Note: this type is marked as 'beforefieldinit'.
			static Item()
			{
				Il2CppClassPointerStore<DropdownMultiSelect.Item>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DropdownMultiSelect>.NativeClassPtr, "Item");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DropdownMultiSelect.Item>.NativeClassPtr);
				DropdownMultiSelect.Item.NativeFieldInfoPtr_itemName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DropdownMultiSelect.Item>.NativeClassPtr, "itemName");
				DropdownMultiSelect.Item.NativeFieldInfoPtr_isOn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DropdownMultiSelect.Item>.NativeClassPtr, "isOn");
				DropdownMultiSelect.Item.NativeFieldInfoPtr_toggleEvents = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DropdownMultiSelect.Item>.NativeClassPtr, "toggleEvents");
				DropdownMultiSelect.Item.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownMultiSelect.Item>.NativeClassPtr, 100671597);
			}

			// Token: 0x0600349B RID: 13467 RVA: 0x00003C40 File Offset: 0x00001E40
			public Item(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000A90 RID: 2704
			// (get) Token: 0x0600349C RID: 13468 RVA: 0x0011A498 File Offset: 0x00118698
			// (set) Token: 0x0600349D RID: 13469 RVA: 0x0011A4C1 File Offset: 0x001186C1
			public unsafe string itemName
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMultiSelect.Item.NativeFieldInfoPtr_itemName);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMultiSelect.Item.NativeFieldInfoPtr_itemName), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000A91 RID: 2705
			// (get) Token: 0x0600349E RID: 13470 RVA: 0x0011A4E8 File Offset: 0x001186E8
			// (set) Token: 0x0600349F RID: 13471 RVA: 0x0011A510 File Offset: 0x00118710
			public unsafe bool isOn
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMultiSelect.Item.NativeFieldInfoPtr_isOn);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMultiSelect.Item.NativeFieldInfoPtr_isOn)) = value;
				}
			}

			// Token: 0x17000A92 RID: 2706
			// (get) Token: 0x060034A0 RID: 13472 RVA: 0x0011A534 File Offset: 0x00118734
			// (set) Token: 0x060034A1 RID: 13473 RVA: 0x0011A568 File Offset: 0x00118768
			public unsafe DropdownMultiSelect.ToggleEvent toggleEvents
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMultiSelect.Item.NativeFieldInfoPtr_toggleEvents);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DropdownMultiSelect.ToggleEvent>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMultiSelect.Item.NativeFieldInfoPtr_toggleEvents), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04002A93 RID: 10899
			private static readonly IntPtr NativeFieldInfoPtr_itemName;

			// Token: 0x04002A94 RID: 10900
			private static readonly IntPtr NativeFieldInfoPtr_isOn;

			// Token: 0x04002A95 RID: 10901
			private static readonly IntPtr NativeFieldInfoPtr_toggleEvents;

			// Token: 0x04002A96 RID: 10902
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
