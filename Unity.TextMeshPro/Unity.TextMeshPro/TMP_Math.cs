using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using UnityEngine;

namespace TMPro
{
	// Token: 0x02000015 RID: 21
	public static class TMP_Math : global::Il2CppSystem.Object
	{
		// Token: 0x0600023C RID: 572 RVA: 0x0000CA68 File Offset: 0x0000AC68
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 907201, RefRangeEnd = 907203, XrefRangeStart = 907201, XrefRangeEnd = 907201, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Approximately(float a, float b)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref a;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Math.NativeMethodInfoPtr_Approximately_Public_Static_Boolean_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600023D RID: 573 RVA: 0x0000CAD0 File Offset: 0x0000ACD0
		[CallerCount(0)]
		public unsafe static int Mod(int a, int b)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref a;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Math.NativeMethodInfoPtr_Mod_Public_Static_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600023E RID: 574 RVA: 0x0000CB38 File Offset: 0x0000AD38
		// Note: this type is marked as 'beforefieldinit'.
		static TMP_Math()
		{
			Il2CppClassPointerStore<TMP_Math>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.TextMeshPro.dll", "TMPro", "TMP_Math");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TMP_Math>.NativeClassPtr);
			TMP_Math.NativeFieldInfoPtr_FLOAT_MAX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Math>.NativeClassPtr, "FLOAT_MAX");
			TMP_Math.NativeFieldInfoPtr_FLOAT_MIN = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Math>.NativeClassPtr, "FLOAT_MIN");
			TMP_Math.NativeFieldInfoPtr_INT_MAX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Math>.NativeClassPtr, "INT_MAX");
			TMP_Math.NativeFieldInfoPtr_INT_MIN = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Math>.NativeClassPtr, "INT_MIN");
			TMP_Math.NativeFieldInfoPtr_FLOAT_UNSET = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Math>.NativeClassPtr, "FLOAT_UNSET");
			TMP_Math.NativeFieldInfoPtr_INT_UNSET = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Math>.NativeClassPtr, "INT_UNSET");
			TMP_Math.NativeFieldInfoPtr_MAX_16BIT = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Math>.NativeClassPtr, "MAX_16BIT");
			TMP_Math.NativeFieldInfoPtr_MIN_16BIT = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Math>.NativeClassPtr, "MIN_16BIT");
			TMP_Math.NativeMethodInfoPtr_Approximately_Public_Static_Boolean_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Math>.NativeClassPtr, 100663567);
			TMP_Math.NativeMethodInfoPtr_Mod_Public_Static_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Math>.NativeClassPtr, 100663568);
		}

		// Token: 0x0600023F RID: 575 RVA: 0x00002240 File Offset: 0x00000440
		public TMP_Math(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x06000240 RID: 576 RVA: 0x0000CC30 File Offset: 0x0000AE30
		// (set) Token: 0x06000241 RID: 577 RVA: 0x0000CC4E File Offset: 0x0000AE4E
		public unsafe static float FLOAT_MAX
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(TMP_Math.NativeFieldInfoPtr_FLOAT_MAX, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TMP_Math.NativeFieldInfoPtr_FLOAT_MAX, (void*)(&value));
			}
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x06000242 RID: 578 RVA: 0x0000CC60 File Offset: 0x0000AE60
		// (set) Token: 0x06000243 RID: 579 RVA: 0x0000CC7E File Offset: 0x0000AE7E
		public unsafe static float FLOAT_MIN
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(TMP_Math.NativeFieldInfoPtr_FLOAT_MIN, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TMP_Math.NativeFieldInfoPtr_FLOAT_MIN, (void*)(&value));
			}
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x06000244 RID: 580 RVA: 0x0000CC90 File Offset: 0x0000AE90
		// (set) Token: 0x06000245 RID: 581 RVA: 0x0000CCAE File Offset: 0x0000AEAE
		public unsafe static int INT_MAX
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TMP_Math.NativeFieldInfoPtr_INT_MAX, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TMP_Math.NativeFieldInfoPtr_INT_MAX, (void*)(&value));
			}
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x06000246 RID: 582 RVA: 0x0000CCC0 File Offset: 0x0000AEC0
		// (set) Token: 0x06000247 RID: 583 RVA: 0x0000CCDE File Offset: 0x0000AEDE
		public unsafe static int INT_MIN
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TMP_Math.NativeFieldInfoPtr_INT_MIN, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TMP_Math.NativeFieldInfoPtr_INT_MIN, (void*)(&value));
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x06000248 RID: 584 RVA: 0x0000CCF0 File Offset: 0x0000AEF0
		// (set) Token: 0x06000249 RID: 585 RVA: 0x0000CD0E File Offset: 0x0000AF0E
		public unsafe static float FLOAT_UNSET
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(TMP_Math.NativeFieldInfoPtr_FLOAT_UNSET, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TMP_Math.NativeFieldInfoPtr_FLOAT_UNSET, (void*)(&value));
			}
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x0600024A RID: 586 RVA: 0x0000CD20 File Offset: 0x0000AF20
		// (set) Token: 0x0600024B RID: 587 RVA: 0x0000CD3E File Offset: 0x0000AF3E
		public unsafe static int INT_UNSET
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TMP_Math.NativeFieldInfoPtr_INT_UNSET, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TMP_Math.NativeFieldInfoPtr_INT_UNSET, (void*)(&value));
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x0600024C RID: 588 RVA: 0x0000CD50 File Offset: 0x0000AF50
		// (set) Token: 0x0600024D RID: 589 RVA: 0x0000CD6E File Offset: 0x0000AF6E
		public unsafe static Vector2 MAX_16BIT
		{
			get
			{
				Vector2 vector;
				IL2CPP.il2cpp_field_static_get_value(TMP_Math.NativeFieldInfoPtr_MAX_16BIT, (void*)(&vector));
				return vector;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TMP_Math.NativeFieldInfoPtr_MAX_16BIT, (void*)(&value));
			}
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x0600024E RID: 590 RVA: 0x0000CD80 File Offset: 0x0000AF80
		// (set) Token: 0x0600024F RID: 591 RVA: 0x0000CD9E File Offset: 0x0000AF9E
		public unsafe static Vector2 MIN_16BIT
		{
			get
			{
				Vector2 vector;
				IL2CPP.il2cpp_field_static_get_value(TMP_Math.NativeFieldInfoPtr_MIN_16BIT, (void*)(&vector));
				return vector;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TMP_Math.NativeFieldInfoPtr_MIN_16BIT, (void*)(&value));
			}
		}

		// Token: 0x040001A1 RID: 417
		private static readonly IntPtr NativeFieldInfoPtr_FLOAT_MAX;

		// Token: 0x040001A2 RID: 418
		private static readonly IntPtr NativeFieldInfoPtr_FLOAT_MIN;

		// Token: 0x040001A3 RID: 419
		private static readonly IntPtr NativeFieldInfoPtr_INT_MAX;

		// Token: 0x040001A4 RID: 420
		private static readonly IntPtr NativeFieldInfoPtr_INT_MIN;

		// Token: 0x040001A5 RID: 421
		private static readonly IntPtr NativeFieldInfoPtr_FLOAT_UNSET;

		// Token: 0x040001A6 RID: 422
		private static readonly IntPtr NativeFieldInfoPtr_INT_UNSET;

		// Token: 0x040001A7 RID: 423
		private static readonly IntPtr NativeFieldInfoPtr_MAX_16BIT;

		// Token: 0x040001A8 RID: 424
		private static readonly IntPtr NativeFieldInfoPtr_MIN_16BIT;

		// Token: 0x040001A9 RID: 425
		private static readonly IntPtr NativeMethodInfoPtr_Approximately_Public_Static_Boolean_Single_Single_0;

		// Token: 0x040001AA RID: 426
		private static readonly IntPtr NativeMethodInfoPtr_Mod_Public_Static_Int32_Int32_Int32_0;
	}
}
