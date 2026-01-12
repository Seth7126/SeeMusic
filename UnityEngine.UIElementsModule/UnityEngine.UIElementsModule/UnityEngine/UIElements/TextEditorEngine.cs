using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x02000183 RID: 387
	public class TextEditorEngine : TextEditor
	{
		// Token: 0x0600146A RID: 5226 RVA: 0x0006293C File Offset: 0x00060B3C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 644302, RefRangeEnd = 644303, XrefRangeStart = 644299, XrefRangeEnd = 644302, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TextEditorEngine(TextEditorEngine.OnDetectFocusChangeFunction detectFocusChange, TextEditorEngine.OnIndexChangeFunction indexChangeFunction)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TextEditorEngine>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(detectFocusChange);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(indexChangeFunction);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditorEngine.NativeMethodInfoPtr__ctor_Public_Void_OnDetectFocusChangeFunction_OnIndexChangeFunction_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000623 RID: 1571
		// (get) Token: 0x0600146B RID: 5227 RVA: 0x000629B8 File Offset: 0x00060BB8
		public unsafe override Rect localPosition
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 644303, XrefRangeEnd = 644308, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TextEditorEngine.NativeMethodInfoPtr_get_localPosition_Internal_Virtual_get_Rect_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600146C RID: 5228 RVA: 0x00062A14 File Offset: 0x00060C14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 644308, XrefRangeEnd = 644309, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnDetectFocusChange()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TextEditorEngine.NativeMethodInfoPtr_OnDetectFocusChange_Internal_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600146D RID: 5229 RVA: 0x00062A64 File Offset: 0x00060C64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 644309, XrefRangeEnd = 644310, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnCursorIndexChange()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TextEditorEngine.NativeMethodInfoPtr_OnCursorIndexChange_Internal_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600146E RID: 5230 RVA: 0x00062AB4 File Offset: 0x00060CB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnSelectIndexChange()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TextEditorEngine.NativeMethodInfoPtr_OnSelectIndexChange_Internal_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600146F RID: 5231 RVA: 0x00062B04 File Offset: 0x00060D04
		// Note: this type is marked as 'beforefieldinit'.
		static TextEditorEngine()
		{
			Il2CppClassPointerStore<TextEditorEngine>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "TextEditorEngine");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TextEditorEngine>.NativeClassPtr);
			TextEditorEngine.NativeFieldInfoPtr_m_DetectFocusChangeFunction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextEditorEngine>.NativeClassPtr, "m_DetectFocusChangeFunction");
			TextEditorEngine.NativeFieldInfoPtr_m_IndexChangeFunction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextEditorEngine>.NativeClassPtr, "m_IndexChangeFunction");
			TextEditorEngine.NativeMethodInfoPtr__ctor_Public_Void_OnDetectFocusChangeFunction_OnIndexChangeFunction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditorEngine>.NativeClassPtr, 100665658);
			TextEditorEngine.NativeMethodInfoPtr_get_localPosition_Internal_Virtual_get_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditorEngine>.NativeClassPtr, 100665659);
			TextEditorEngine.NativeMethodInfoPtr_OnDetectFocusChange_Internal_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditorEngine>.NativeClassPtr, 100665660);
			TextEditorEngine.NativeMethodInfoPtr_OnCursorIndexChange_Internal_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditorEngine>.NativeClassPtr, 100665661);
			TextEditorEngine.NativeMethodInfoPtr_OnSelectIndexChange_Internal_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditorEngine>.NativeClassPtr, 100665662);
		}

		// Token: 0x06001470 RID: 5232 RVA: 0x00062BC0 File Offset: 0x00060DC0
		public TextEditorEngine(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000621 RID: 1569
		// (get) Token: 0x06001471 RID: 5233 RVA: 0x00062BCC File Offset: 0x00060DCC
		// (set) Token: 0x06001472 RID: 5234 RVA: 0x00062C00 File Offset: 0x00060E00
		public unsafe TextEditorEngine.OnDetectFocusChangeFunction m_DetectFocusChangeFunction
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextEditorEngine.NativeFieldInfoPtr_m_DetectFocusChangeFunction);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TextEditorEngine.OnDetectFocusChangeFunction>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextEditorEngine.NativeFieldInfoPtr_m_DetectFocusChangeFunction), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000622 RID: 1570
		// (get) Token: 0x06001473 RID: 5235 RVA: 0x00062C28 File Offset: 0x00060E28
		// (set) Token: 0x06001474 RID: 5236 RVA: 0x00062C5C File Offset: 0x00060E5C
		public unsafe TextEditorEngine.OnIndexChangeFunction m_IndexChangeFunction
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextEditorEngine.NativeFieldInfoPtr_m_IndexChangeFunction);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TextEditorEngine.OnIndexChangeFunction>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextEditorEngine.NativeFieldInfoPtr_m_IndexChangeFunction), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000E43 RID: 3651
		private static readonly IntPtr NativeFieldInfoPtr_m_DetectFocusChangeFunction;

		// Token: 0x04000E44 RID: 3652
		private static readonly IntPtr NativeFieldInfoPtr_m_IndexChangeFunction;

		// Token: 0x04000E45 RID: 3653
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_OnDetectFocusChangeFunction_OnIndexChangeFunction_0;

		// Token: 0x04000E46 RID: 3654
		private static readonly IntPtr NativeMethodInfoPtr_get_localPosition_Internal_Virtual_get_Rect_0;

		// Token: 0x04000E47 RID: 3655
		private static readonly IntPtr NativeMethodInfoPtr_OnDetectFocusChange_Internal_Virtual_Void_0;

		// Token: 0x04000E48 RID: 3656
		private static readonly IntPtr NativeMethodInfoPtr_OnCursorIndexChange_Internal_Virtual_Void_0;

		// Token: 0x04000E49 RID: 3657
		private static readonly IntPtr NativeMethodInfoPtr_OnSelectIndexChange_Internal_Virtual_Void_0;

		// Token: 0x02000184 RID: 388
		public sealed class OnDetectFocusChangeFunction : MulticastDelegate
		{
			// Token: 0x06001475 RID: 5237 RVA: 0x00062C84 File Offset: 0x00060E84
			[CallerCount(1182)]
			[CachedScanResults(RefRangeStart = 159423, RefRangeEnd = 160605, XrefRangeStart = 159423, XrefRangeEnd = 160605, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OnDetectFocusChangeFunction(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TextEditorEngine.OnDetectFocusChangeFunction>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditorEngine.OnDetectFocusChangeFunction.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001476 RID: 5238 RVA: 0x00062CFC File Offset: 0x00060EFC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Invoke()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditorEngine.OnDetectFocusChangeFunction.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001477 RID: 5239 RVA: 0x00062D3E File Offset: 0x00060F3E
			// Note: this type is marked as 'beforefieldinit'.
			static OnDetectFocusChangeFunction()
			{
				Il2CppClassPointerStore<TextEditorEngine.OnDetectFocusChangeFunction>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TextEditorEngine>.NativeClassPtr, "OnDetectFocusChangeFunction");
				TextEditorEngine.OnDetectFocusChangeFunction.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditorEngine.OnDetectFocusChangeFunction>.NativeClassPtr, 100665663);
				TextEditorEngine.OnDetectFocusChangeFunction.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditorEngine.OnDetectFocusChangeFunction>.NativeClassPtr, 100665664);
			}

			// Token: 0x06001478 RID: 5240 RVA: 0x00002ABA File Offset: 0x00000CBA
			public OnDetectFocusChangeFunction(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06001479 RID: 5241 RVA: 0x00062D7C File Offset: 0x00060F7C
			public static implicit operator TextEditorEngine.OnDetectFocusChangeFunction(Action A_0)
			{
				return DelegateSupport.ConvertDelegate<TextEditorEngine.OnDetectFocusChangeFunction>(A_0);
			}

			// Token: 0x0600147A RID: 5242 RVA: 0x00062D84 File Offset: 0x00060F84
			public static TextEditorEngine.OnDetectFocusChangeFunction operator +(TextEditorEngine.OnDetectFocusChangeFunction A_0, TextEditorEngine.OnDetectFocusChangeFunction A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<TextEditorEngine.OnDetectFocusChangeFunction>();
			}

			// Token: 0x0600147B RID: 5243 RVA: 0x00062D92 File Offset: 0x00060F92
			public static TextEditorEngine.OnDetectFocusChangeFunction operator -(TextEditorEngine.OnDetectFocusChangeFunction A_0, TextEditorEngine.OnDetectFocusChangeFunction A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<TextEditorEngine.OnDetectFocusChangeFunction>();
				}
				return delegate2;
			}

			// Token: 0x04000E4A RID: 3658
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04000E4B RID: 3659
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0;
		}

		// Token: 0x02000185 RID: 389
		public sealed class OnIndexChangeFunction : MulticastDelegate
		{
			// Token: 0x0600147C RID: 5244 RVA: 0x00062DA4 File Offset: 0x00060FA4
			[CallerCount(1182)]
			[CachedScanResults(RefRangeStart = 159423, RefRangeEnd = 160605, XrefRangeStart = 159423, XrefRangeEnd = 160605, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OnIndexChangeFunction(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TextEditorEngine.OnIndexChangeFunction>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditorEngine.OnIndexChangeFunction.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600147D RID: 5245 RVA: 0x00062E1C File Offset: 0x0006101C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Invoke()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditorEngine.OnIndexChangeFunction.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600147E RID: 5246 RVA: 0x00062E5E File Offset: 0x0006105E
			// Note: this type is marked as 'beforefieldinit'.
			static OnIndexChangeFunction()
			{
				Il2CppClassPointerStore<TextEditorEngine.OnIndexChangeFunction>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TextEditorEngine>.NativeClassPtr, "OnIndexChangeFunction");
				TextEditorEngine.OnIndexChangeFunction.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditorEngine.OnIndexChangeFunction>.NativeClassPtr, 100665665);
				TextEditorEngine.OnIndexChangeFunction.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditorEngine.OnIndexChangeFunction>.NativeClassPtr, 100665666);
			}

			// Token: 0x0600147F RID: 5247 RVA: 0x00002ABA File Offset: 0x00000CBA
			public OnIndexChangeFunction(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06001480 RID: 5248 RVA: 0x00062E9C File Offset: 0x0006109C
			public static implicit operator TextEditorEngine.OnIndexChangeFunction(Action A_0)
			{
				return DelegateSupport.ConvertDelegate<TextEditorEngine.OnIndexChangeFunction>(A_0);
			}

			// Token: 0x06001481 RID: 5249 RVA: 0x00062EA4 File Offset: 0x000610A4
			public static TextEditorEngine.OnIndexChangeFunction operator +(TextEditorEngine.OnIndexChangeFunction A_0, TextEditorEngine.OnIndexChangeFunction A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<TextEditorEngine.OnIndexChangeFunction>();
			}

			// Token: 0x06001482 RID: 5250 RVA: 0x00062EB2 File Offset: 0x000610B2
			public static TextEditorEngine.OnIndexChangeFunction operator -(TextEditorEngine.OnIndexChangeFunction A_0, TextEditorEngine.OnIndexChangeFunction A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<TextEditorEngine.OnIndexChangeFunction>();
				}
				return delegate2;
			}

			// Token: 0x04000E4C RID: 3660
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04000E4D RID: 3661
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0;
		}
	}
}
